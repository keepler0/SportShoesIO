using FluentValidation;
using SportShoes.Data;
using SportShoes.Entities;
using SportShoes.Services.Common;
using SportShoes.Services.DTOs.SportShoe;
using SportShoes.Services.Enums;
using SportShoes.Services.Interfaces;
using SportShoes.Services.Mappers;
using System.Net;

namespace SportShoes.Services.Services
{
    public class SportShoeService : ISportShoeService
    {
        private readonly IValidator<SportShoe> _sportShoeValidator;
        private readonly IUnitOfWork _unitOfWork;

        public SportShoeService(IValidator<SportShoe> sportShoeValidator, 
                                IUnitOfWork unitOfWork)
        {
            _sportShoeValidator = sportShoeValidator;
            _unitOfWork = unitOfWork;
        }

        public Result Add(SportShoeCreateDto sportShoeCreateDto)
        {
            var sportShoe=SportShoeMapper.ToSportShoeEntity(sportShoeCreateDto);
            var result=_sportShoeValidator.Validate(sportShoe);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                {
                    return Result.Failure(result.Errors
                                                .Select(e => e.ErrorMessage)
                                                .ToList());
                }
            }
            if (_unitOfWork.SportShoes.Exist(sportShoeCreateDto.Model, 
                                              sportShoeCreateDto.BrandId, 
                                              sportShoeCreateDto.SportId, 
                                              sportShoeCreateDto.SizeId))
            {
                return Result.Failure("Sport shoe already exist!");
            }
            try
            {
                _unitOfWork.SportShoes.Add(sportShoe);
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
            try
            {
                if (_unitOfWork.SportShoes.GetById(id) is null)
                {
                    return Result.Failure("Sport shoe not found!");
                }
                _unitOfWork.SportShoes.Delete(id);
                _unitOfWork.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        public Result<List<SportShoeListDto>> GetAll()
        {
            var sportShoes = _unitOfWork.SportShoes.GetAll()
                                                   .Select(s => SportShoeMapper.ToSportShoeListDto(s))
                                                   .ToList();
            return Result<List<SportShoeListDto>>.Success(sportShoes);
        }

        public Result<SportShoeListDto> GetById(int id)
        {
            var sportShoe = _unitOfWork.SportShoes.GetById(id);
            if (sportShoe is null) return Result<SportShoeListDto>.Failure("Sport shoe not found");
            return Result<SportShoeListDto>.Success(SportShoeMapper.ToSportShoeListDto(sportShoe));
        }

        public Result<SportShoeDetailDto> GetDetail(int id)
        {
            var sportShoe = _unitOfWork.SportShoes.GetById(id);
            if (sportShoe is null) return Result<SportShoeDetailDto>.Failure("Sport shoe not found");
            return Result<SportShoeDetailDto>.Success(SportShoeMapper.ToSportShoeDetailDto(sportShoe));
        }

        public Result<SportShoeUpdateDto> GetSportShoeForUpdate(int id)
        {
            var sportShoe = _unitOfWork.SportShoes.GetById(id);
            if (sportShoe is null) return Result<SportShoeUpdateDto>.Failure("Sport shoe not found");
            return Result<SportShoeUpdateDto>.Success(SportShoeMapper.ToSportShoeUpdateDto(sportShoe));
        }
        public Result<List<SportShoeListDto>>GetSportShoeGrouped(SportShoeGroupBy groupedBy,
                                                                 int? brandId=null,
                                                                 int? sportId=null,
                                                                 int? sizeId=null)
        {
            var query = _unitOfWork.SportShoes.Query();
            List<SportShoeListDto> list = [];
            switch (groupedBy)
            {
                case SportShoeGroupBy.Brand:
                    query = query.Where(s => s.BrandId == brandId);
                    break;
                case SportShoeGroupBy.Sport:
                    query = query.Where(s => s.SportId == sportId); 
                    break;
                case SportShoeGroupBy.Size:
                    query = query.Where(s => s.SizeId == sizeId);
                    break;
            }
            list = query.Select(s => new SportShoeListDto
                                    {
                                        SportShoeId = s.SportShoeId,
                                        Model = s.Model,
                                        Price = s.Price,
                                        ReleaseDate = s.ReleaseDate,
                                        BrandName = s.Brand!.BrandName,
                                        SportName = s.Sport!.SportName,
                                        Size = s.Size!.Number,
                                        GenreName = s.Genre!.GenreName
                                    })
                        .ToList();
            return Result<List<SportShoeListDto>>.Success(list);
        }

        //public Result<List<SportShoeGroupedByDto>> GetSportShoeGrouped(SportShoeGroupBy groupedBy)
        //{
        //    var query = _unitOfWork.SportShoes.Query();
        //    List<SportShoeGroupedByDto> groupedList = [];
        //    switch (groupedBy)
        //    {
        //        case SportShoeGroupBy.Brand:
        //            groupedList = query.GroupBy(s => new { s.BrandId, s.Brand!.BrandName })
        //                 .Select(g => new SportShoeGroupedByDto
        //                 {
        //                     Id = g.Key.BrandId,
        //                     EntityName = g.Key.BrandName,
        //                     TotalCount = g.Count()
        //                 }).ToList();
        //            break;
        //        case SportShoeGroupBy.Sport:
        //            groupedList = query.GroupBy(s => new { s.SportId, s.Sport!.SportName })
        //                 .Select(g => new SportShoeGroupedByDto
        //                 {
        //                     Id = g.Key.SportId,
        //                     EntityName = g.Key.SportName,
        //                     TotalCount = g.Count()
        //                 }).ToList();
        //            break;
        //        case SportShoeGroupBy.Size:
        //            groupedList = query.GroupBy(s => new { s.SizeId, s.Size!.Number })
        //                 .Select(g => new SportShoeGroupedByDto
        //                 {
        //                     Id = g.Key.SizeId,
        //                     Size = g.Key.Number,
        //                     TotalCount = g.Count()
        //                 }).ToList();
        //            break;
        //    }

        //    if (groupedList == null || groupedList.Count == 0)
        //    {
        //        return Result<List<SportShoeGroupedByDto>>.Failure("Data not found!");
        //    }

        //    return Result<List<SportShoeGroupedByDto>>.Success(groupedList);
        //}

        public Result<List<int>> GetSportShoeIds()
        {
            var ids = _unitOfWork.SportShoes
                                 .Query()
                                 .Select(s => s.SportShoeId)
                                 .ToList();
            if (ids is null || ids.Count==0)
            {
                return Result<List<int>>.Failure("Error al conseguir los ids");
            }
            return Result<List<int>>.Success(ids);
        }

        public Result<List<SportShoeListDto>> GetSportShoeOrdered(SportShoeOrderBy? orderBy)
        {
            var query = _unitOfWork.SportShoes.Query();
            List<SportShoeListDto> orderedList = [];
            switch (orderBy)
            {
                case SportShoeOrderBy.PriceAscending:
                    query.OrderBy(s => s.Price);
                    break;
                case SportShoeOrderBy.PriceDescending:
                    query.OrderByDescending(s => s.Price);
                    break;
                case SportShoeOrderBy.ModelAscending:
                    query.OrderBy(s => s.Model);
                    break;
                case SportShoeOrderBy.ModelDescending:
                    query.OrderByDescending(s => s.Model);
                    break;
                case SportShoeOrderBy.BrandAscending:
                    query.OrderBy(s => s.Brand!.BrandName);
                    break;
                case SportShoeOrderBy.BrandDescending:
                    query.OrderByDescending(s => s.Brand!.BrandName);
                    break;
            }
            orderedList=query.Select(s => new SportShoeListDto
                             {
                                 SportShoeId = s.SportShoeId,
                                 Model = s.Model,
                                 Price = s.Price,
                                 ReleaseDate = s.ReleaseDate,
                                 BrandName = s.Brand!.BrandName,
                                 SportName = s.Sport!.SportName,
                                 Size = s.Size!.Number,
                                 GenreName = s.Genre!.GenreName
                             })
                            .ToList();
            return Result<List<SportShoeListDto>>.Success(orderedList);
        }

        public Result Update(SportShoeUpdateDto sportShoeUpdateDto)
        {
            var sportShoeInDb = _unitOfWork.SportShoes.GetById(sportShoeUpdateDto.SportShoeId);
            if (sportShoeInDb is null)
            {
                return Result.Failure("Sport shoe not found");
            }
            var sportShoeToValidate = SportShoeMapper.ToSportShoeEntity(sportShoeUpdateDto);
            var result = _sportShoeValidator.Validate(sportShoeToValidate);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                {
                    return Result.Failure(result.Errors
                                                .Select(e => e.ErrorMessage)
                                                .ToList());
                }
            }
            sportShoeInDb.Model = sportShoeUpdateDto.Model;
            sportShoeInDb.Price= sportShoeUpdateDto.Price;
            sportShoeInDb.ReleaseDate= sportShoeUpdateDto.ReleaseDate;
            sportShoeInDb.IsActive= sportShoeUpdateDto.IsActive;
            sportShoeInDb.BrandId= sportShoeUpdateDto.BrandId;
            sportShoeInDb.SportId= sportShoeUpdateDto.SportId;
            sportShoeInDb.SizeId= sportShoeUpdateDto.SizeId;
            sportShoeInDb.GenreId= sportShoeUpdateDto.GenreId;

            if (_unitOfWork.SportShoes.Exist(sportShoeInDb.Model, 
                                              sportShoeInDb.BrandId, 
                                              sportShoeInDb.SportId, 
                                              sportShoeInDb.SizeId, 
                                              sportShoeInDb.SportShoeId))
            {
                return Result.Failure("The book already exist!");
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
