using FluentValidation;
using SportShoes.Data;
using SportShoes.Entities;
using SportShoes.Services.Common;
using SportShoes.Services.DTOs.Size;
using SportShoes.Services.Interfaces;
using SportShoes.Services.Mappers;

namespace SportShoes.Services.Services
{
    public class SizeService : ISizeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<Size> _sizeValidator;

        public SizeService(IUnitOfWork unitOfWork,
                           IValidator<Size> sizeValidator)
        {
            _unitOfWork = unitOfWork;
            _sizeValidator = sizeValidator;
        }

        public Result<List<SizeListDto>> GetAll()
        {
            var sizes = _unitOfWork.Sizes
                                    .GetAll()
                                    //.Where(b=>b.isActive==true)
                                    .Select(z => SizeMapper.ToSizeListDto(z))
                                    .ToList();
            return Result<List<SizeListDto>>.Success(sizes);
        }

        public Result<SizeListDto> GetById(int id)
        {
            var sizeInDb = _unitOfWork.Sizes.GetById(id);
            if (sizeInDb is null)
                return Result<SizeListDto>.Failure("Size not found!");
            return Result<SizeListDto>.Success(SizeMapper.ToSizeListDto(sizeInDb));
        }

        public Result<SizeUpdateDto> GetSizeForUpdate(int id)
        {
            var sizeInDb = _unitOfWork.Sizes.GetById(id);
            if (sizeInDb is null) return Result<SizeUpdateDto>.Failure("Size not found!");
            return Result<SizeUpdateDto>.Success(SizeMapper.ToSizeUpdateDto(sizeInDb));
        }

        public Result<List<int>> GetSizesIds()
        {
            var ids = _unitOfWork.Sizes
                                 .Query()
                                 .Select(z => z.SizeId)
                                 .ToList();
            if (ids is null || ids.Count == 0)
            {
                return Result<List<int>>.Failure("Error al conseguir los ids");
            }
            return Result<List<int>>.Success(ids);
        }

        public Result Update(SizeUpdateDto sizeUpdateDto)
        {
            var sizeToValidate = SizeMapper.ToSizeEntity(sizeUpdateDto);
            var result = _sizeValidator.Validate(sizeToValidate);
            if (!result.IsValid)
            {
                foreach (var item in result.Errors)
                {
                    return Result.Failure(result.Errors
                                                .Select(e => e.ErrorMessage)
                                                .ToList());
                }
            }
            var sizeInDb = _unitOfWork.Sizes.GetById(sizeUpdateDto.SizeId);
            if (sizeInDb is null)
            {
                return Result.Failure("Size not found!");
            }
            sizeInDb.Number = sizeUpdateDto.Number;
            sizeInDb.IsActive = sizeUpdateDto.IsActive;
            if (_unitOfWork.Sizes.Exist(sizeInDb.Number, sizeInDb.SizeId))
            {
                return Result.Failure("Size already exist!");
            }
            try
            {
                _unitOfWork.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }
    }
}
