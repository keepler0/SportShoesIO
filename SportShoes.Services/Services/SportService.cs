using FluentValidation;
using SportShoes.Data;
using SportShoes.Entities;
using SportShoes.Services.Common;
using SportShoes.Services.DTOs.Brand;
using SportShoes.Services.DTOs.Sport;
using SportShoes.Services.Interfaces;
using SportShoes.Services.Mappers;

namespace SportShoes.Services.Services
{
    public class SportService : ISportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<Sport> _sportValidator;

        public SportService(IUnitOfWork unitOfWork,
                            IValidator<Sport> sportValidator)
        {
            _unitOfWork = unitOfWork;
            _sportValidator = sportValidator;
        }

        public Result Add(SportCreateDto sportCreateDto)
        {
            var sport = SportMapper.ToSportEntity(sportCreateDto);
            var result = _sportValidator.Validate(sport);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                {
                    return Result.Failure(result.Errors
                                                .Select(e => e.ErrorMessage)
                                                .ToList());
                }
            }
            if (_unitOfWork.Sports.Exists(sport.SportName))
            {
                return Result.Failure("Sport already exist!");
            }
            try
            {
                _unitOfWork.Sports.Add(sport);
                _unitOfWork.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        public Result Delete(int id)
        {
            var sportInDb = _unitOfWork.Sports.GetById(id);
            if (sportInDb is null)
            {
                return Result.Failure("Sport not found!");
            }
            if (_unitOfWork.Sports.HasSportShoes(id))
            {
                return Result.Failure("Delete denied....sport with associated shoes");
            }
            try
            {
                _unitOfWork.Sports.Delete(id);
                _unitOfWork.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        public Result<List<SportListDto>> GetAll()
        {
            var sports = _unitOfWork.Sports
                                    .GetAll()
                                    //.Where(s=>s.IsActive==true)
                                    .Select(s => SportMapper.ToSportListDto(s))
                                    .ToList();
            return Result<List<SportListDto>>.Success(sports);
        }

        public Result<SportUpdateDto> GetSportForUpdate(int id)
        {
            var sportInDb = _unitOfWork.Sports.GetById(id);
            if (sportInDb is null)
            {
                return Result<SportUpdateDto>.Failure("Sport not found!");   
            }
            return Result<SportUpdateDto>.Success(SportMapper.ToSportUpdateDto(sportInDb));
        }

        public Result<SportListDto> GetById(int id)
        {
            var sportInDb=_unitOfWork.Sports.GetById(id);
            if (sportInDb is null)
            {
                return Result<SportListDto>.Failure("Sport not found!");
            }
            return Result<SportListDto>.Success(SportMapper.ToSportListDto(sportInDb));
        }

        public Result<List<int>> GetSportIds()
        {
            var ids = _unitOfWork.Sports
                                 .Query()
                                 .Select(s => s.SportId)
                                 .ToList();
            if (ids is null || ids.Count==0)
            {
                return Result<List<int>>.Failure("Error al conseguir los ids");
            }
            return Result<List<int>>.Success(ids);
        }

        public Result Update(SportUpdateDto sportUpdateDto)
        {
            var sportToValidate = SportMapper.ToSportEntity(sportUpdateDto);
            var result = _sportValidator.Validate(sportToValidate);
            if (!result.IsValid)
            {
                foreach (var item in result.Errors)
                {
                    return Result.Failure(result.Errors
                                                .Select(e => e.ErrorMessage)
                                                .ToList());
                }
            }
            var sportInDb = _unitOfWork.Sports.GetById(sportUpdateDto.SportId);
            if (sportInDb == null)
            {
                return Result.Failure("Sport not found!");
            }
            sportInDb.SportName= sportUpdateDto.SportName;
            sportInDb.IsActive = sportUpdateDto.IsActive;
            if (_unitOfWork.Sports.Exists(sportInDb.SportName,sportInDb.SportId))
            {
                return Result.Failure("Sport already exist!");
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
