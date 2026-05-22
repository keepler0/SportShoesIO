using FluentValidation;
using SportShoes.Data;
using SportShoes.Entities;
using SportShoes.Services.Common;
using SportShoes.Services.DTOs.Brand;
using SportShoes.Services.Interfaces;
using SportShoes.Services.Mappers;

namespace SportShoes.Services.Services
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<Brand> _brandValidator;

        public BrandService(IUnitOfWork unitOfWork,
                            IValidator<Brand> brandValidator)
        {
            _unitOfWork = unitOfWork;
            _brandValidator = brandValidator;
        }

        public Result Add(BrandCreateDto brandCreateDto)
        {
            var brand = BrandMapper.ToBrandEntity(brandCreateDto);
            var result = _brandValidator.Validate(brand);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                {
                    return Result.Failure(result.Errors
                                                .Select(e => e.ErrorMessage)
                                                .ToList());
                }
            }
            if (_unitOfWork.Brands.Exists(brand.BrandName))
            {
                return Result.Failure("Brand already exist!");
            }
            try
            {
                _unitOfWork.Brands.Add(brand);
                _unitOfWork.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure($"Data base error...{ex.Message}");
            }
        }

        public Result Delete(int id)
        {
            var brandInDb = _unitOfWork.Brands.GetById(id);
            if (brandInDb is null)
                return Result.Failure("Brand not found!");
            if (_unitOfWork.Brands.HasSportShoes(id))
                return Result.Failure("Delete denied....brand with associated shoes");
            try
            {
                _unitOfWork.Brands.Delete(id);
                _unitOfWork.Save(); 
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        public Result<List<BrandListDto>> GetAll()
        {
            var brands = _unitOfWork.Brands
                                    .GetAll()
                                    //.Where(b=>b.isActive==true)
                                    .Select(b => BrandMapper.ToBrandListDto(b))
                                    .ToList();
            return Result<List<BrandListDto>>.Success(brands);
        }

        public Result<BrandUpdateDto> GetBrandForUpdate(int id)
        {
            var brandInDb = _unitOfWork.Brands.GetById(id);
            if (brandInDb is null) return Result<BrandUpdateDto>.Failure("Brand not found!");
            return Result<BrandUpdateDto>.Success(BrandMapper.ToBrandUpdateDto(brandInDb));
        }

        public Result<List<int>> GetBrandIds()
        {
            var ids = _unitOfWork.Brands
                                 .Query()
                                 .Select(b => b.BrandId)
                                 .ToList();
            return Result<List<int>>.Success(ids);
        }

        public Result<BrandListDto> GetById(int id)
        {
            var brandInDb=_unitOfWork.Brands.GetById(id);
            if (brandInDb is null) 
                return Result<BrandListDto>.Failure("Brand not found!");
            return Result<BrandListDto>.Success(BrandMapper.ToBrandListDto(brandInDb));
        }

        public Result Update(BrandUpdateDto brandUpdateDto)
        {
            var brandToValidate = BrandMapper.ToBrandEntity(brandUpdateDto);
            var result = _brandValidator.Validate(brandToValidate);
            if (!result.IsValid)
            {
                foreach (var item in result.Errors)
                {
                    return Result.Failure(result.Errors
                                                .Select(e => e.ErrorMessage)
                                                .ToList());
                }
            }
            var brandInDb = _unitOfWork.Brands.GetById(brandUpdateDto.BrandId);
            if (brandInDb is null)
            {
                return Result.Failure("Brand not found!");
            }
            brandInDb.BrandName= brandUpdateDto.BrandName;
            brandInDb.Country= brandUpdateDto.Country;
            brandInDb.isActive= brandUpdateDto.IsActive;
            if (_unitOfWork.Brands.Exists(brandInDb.BrandName,brandInDb.BrandId))
            {
                return Result.Failure("Brand already exist!");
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
