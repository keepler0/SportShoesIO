using Microsoft.Extensions.DependencyInjection;
using SportShoes.ConsoleUI.ConsoleExtensions;
using SportShoes.IoC;
using SportShoes.Services.Common;
using SportShoes.Services.DTOs.Brand;
using SportShoes.Services.DTOs.Sport;
using SportShoes.Services.DTOs.SportShoe;
using SportShoes.Services.Enums;
using SportShoes.Services.Interfaces;

namespace SportShoes.ConsoleUI
{
    internal class Program
    {
        static IServiceProvider serviceProvider = DependencyInjectionContainer.Configure();
        static void Main(string[] args)
        {
            #region MainMenu
            bool closeApplication = true;
            do
            {
                Console.WriteLine("Shoes Manager-----Main Menu");
                string[] options = ["Brands", "Sports", "Sizes", "Sport shoes", "Exit"];
                var optionSelected = ConsoleExtension.ReadIntOption("Select any option: ", options);
                switch (optionSelected)
                {
                    case 0:
                        BrandsMenu();
                        break;
                    case 1:
                        SportsMenu();
                        break;
                    case 2:
                        SizesMenu();
                        break;
                    case 3:
                        SportShoesMenu();
                        break;
                    case 4:
                        closeApplication = false;
                        break;
                }
            } while (closeApplication);
            #endregion
        }
        #region SportShoeMenu
        private static void SportShoesMenu()
        {
            using (var scoped = serviceProvider.CreateScope())
            {
                var sportShoeService = scoped.ServiceProvider.GetRequiredService<ISportShoeService>();
                var sportService = scoped.ServiceProvider.GetRequiredService<ISportService>();
                var brandService = scoped.ServiceProvider.GetRequiredService<IBrandService>();
                var sizeService = scoped.ServiceProvider.GetRequiredService<ISizeService>();
                var genreService = scoped.ServiceProvider.GetRequiredService<IGenreService>();
                do
                {
                    Console.Clear();
                    Console.WriteLine("Sport shoes Manager-----Sport shoes menu");
                    string[] options = ["Shoes list",
                                        "Add shoes",
                                        "Update shoes",
                                        "Delete shoes",
                                        "Filter shoes",
                                        "Order list",
                                        "Exit"];
                    var optionSelected = ConsoleExtension.ReadIntOption("Select any option: ", options);
                    switch (optionSelected)
                    {
                        case 0:
                            SportShoesList(sportShoeService);
                            break;
                        case 1:
                            AddSportShoes(sportShoeService,
                                          sportService,
                                          brandService,
                                          sizeService,
                                          genreService);
                            break;
                        case 2:
                            UpdateSportShoes(sportShoeService,
                                             sportService,
                                             brandService,
                                             sizeService,
                                             genreService);
                            break;
                        case 3:
                            DeleteSportShoe(sportShoeService);
                            break;
                        case 4:
                            FilterShoes(sportShoeService,
                                        brandService,
                                        sportService,
                                        sizeService);
                            break;
                        case 5:
                            SportShoesOrdered(sportShoeService);
                            break;
                        case 6:
                            Console.WriteLine("Returning to the main menu....");
                            ConsoleExtension.CleanScreen();
                            return;
                    }
                } while (true);
            }
        }

        private static void SportShoesOrdered(ISportShoeService sportShoeService)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("menu----order by");
                string[] options = ["Model",
                                    "Price",
                                    "Brand",
                                    "Exit"];
                var optionSelected = ConsoleExtension.ReadIntOption("Select any option: ", options);
                switch (optionSelected)
                {
                    case 0:
                        SportShoesOrderByModel(sportShoeService);
                        break;
                    case 1:
                        SportShoesOrderByPrice(sportShoeService);
                        break;
                    case 2:
                        SportShoesOrderByBrand(sportShoeService);
                        break;
                    case 3:
                        Console.WriteLine("Returning to the sport shoes menu....");
                        ConsoleExtension.CleanScreen();
                        return;
                }
            } while (true);
        }

        private static void SportShoesOrderByBrand(ISportShoeService sportShoeService)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("order by brand");
                string[] options = ["Ascending",
                                    "Descending",
                                    "Exit"];
                var optionSelected = ConsoleExtension.ReadIntOption("Select any option: ", options);
                switch (optionSelected)
                {
                    case 0:
                        ShowSportShoes(sportShoeService, SportShoeOrderBy.BrandAscending);
                        break;
                    case 1:
                        ShowSportShoes(sportShoeService, SportShoeOrderBy.BrandDescending);
                        break;
                    case 2:
                        Console.WriteLine("Returning to the order by menu....");
                        ConsoleExtension.CleanScreen();
                        return;
                }
                ConsoleExtension.CleanScreen("Press ENTER to continue....");
            } while (true);

        }

        private static void SportShoesOrderByPrice(ISportShoeService sportShoeService)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("order by price");
                string[] options = ["Ascending",
                                    "Descending",
                                    "Exit"];
                var optionSelected = ConsoleExtension.ReadIntOption("Select any option: ", options);
                switch (optionSelected)
                {
                    case 0:
                        ShowSportShoes(sportShoeService, SportShoeOrderBy.PriceAscending);
                        break;
                    case 1:
                        ShowSportShoes(sportShoeService, SportShoeOrderBy.PriceDescending);
                        break;
                    case 2:
                        Console.WriteLine("Returning to the order by menu....");
                        ConsoleExtension.CleanScreen();
                        return;
                }
                ConsoleExtension.CleanScreen("Press ENTER to continue....");
            } while (true);
        }

        private static void SportShoesOrderByModel(ISportShoeService sportShoeService)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("order by model");
                string[] options = ["Ascending",
                                    "Descending",
                                    "Exit"];
                var optionSelected = ConsoleExtension.ReadIntOption("Select any option: ", options);
                switch (optionSelected)
                {
                    case 0:
                        ShowSportShoes(sportShoeService, SportShoeOrderBy.ModelAscending);
                        break;
                    case 1:
                        ShowSportShoes(sportShoeService, SportShoeOrderBy.ModelDescending);
                        break;
                    case 2:
                        Console.WriteLine("Returning to the order by menu....");
                        ConsoleExtension.CleanScreen();
                        return;
                }
                ConsoleExtension.CleanScreen("Press ENTER to continue....");
            } while (true);
        }

        private static void FilterShoes(ISportShoeService sportShoeService,
                                        IBrandService brandService,
                                        ISportService sportService,
                                        ISizeService sizeService)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("Filter menu----filter by");
                string[] options = ["Brand",
                                    "Sport",
                                    "Size",
                                    "Exit"];
                var optionSelected = ConsoleExtension.ReadIntOption("Select any option: ", options);

                switch (optionSelected)
                {
                    case 0:
                        ShowShoesByBrand(sportShoeService, brandService);
                        break;
                    case 1:
                        ShowShoesBySport(sportShoeService, sportService);
                        break;
                    case 2:
                        ShowShoesBySize(sportShoeService, sizeService);
                        break;
                    case 3:
                        Console.WriteLine("Returning to the sport shoes menu....");
                        ConsoleExtension.CleanScreen();
                        return;
                }
            } while (true);

        }

        private static void ShowShoesBySize(ISportShoeService sportShoeService, ISizeService sizeService)
        {
            Console.Clear();
            Console.WriteLine("Filter by size");
            ShowSizes(sizeService);
            var sizeIds = sizeService.GetSizesIds().Value!;
            var sizeIdSelected = ConsoleExtension.ReadIntOption("Select an size id: ", sizeIds);
            var result = sportShoeService.GetSportShoeGrouped(SportShoeGroupBy.Size, null, null, sizeIdSelected);
            if (result.IsFailure || result.Value is null || !result.Value.Any())
            {
                ConsoleExtension.ShowErrors(["No records found!"]);
                ConsoleExtension.CleanScreen("Press ENTER to continue.....");
            }
            var groupedShoes = result.Value!;
            var tableProperties = new[] { "Id", "Brand", "Model", "Size", "Price", "Sport", "Genre", "Release date" };
            ConsoleExtension.ShowTable(tableProperties, groupedShoes);
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
            return;
        }

        private static void ShowShoesBySport(ISportShoeService sportShoeService, ISportService sportService)
        {
            Console.Clear();
            Console.WriteLine("Filter by Sport");
            ShowSports(sportService);
            var sportIds = sportService.GetSportIds().Value!;
            var sportIdSelected = ConsoleExtension.ReadIntOption("Select an sport id: ", sportIds);
            var result = sportShoeService.GetSportShoeGrouped(SportShoeGroupBy.Sport, null, sportIdSelected);
            if (result.IsFailure || result.Value is null || !result.Value.Any())
            {
                ConsoleExtension.ShowErrors(["No records found!"]);
                ConsoleExtension.CleanScreen("Press ENTER to continue.....");
            }
            var groupedShoes = result.Value!;
            var tableProperties = new[] { "Id", "Brand", "Model", "Size", "Price", "Sport", "Genre", "Release date" };
            ConsoleExtension.ShowTable(tableProperties, groupedShoes);
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
            return;
        }

        private static void ShowShoesByBrand(ISportShoeService sportShoeService, IBrandService brandService)
        {
            Console.Clear();
            Console.WriteLine("Filter by Brand");
            ShowBrands(brandService);
            var brandIds = brandService.GetBrandIds().Value!;
            var brandIdSelected = ConsoleExtension.ReadIntOption("Select an brand id: ", brandIds);
            var result = sportShoeService.GetSportShoeGrouped(SportShoeGroupBy.Brand, brandIdSelected);
            if (result.IsFailure || result.Value is null || !result.Value.Any())
            {
                ConsoleExtension.ShowErrors(["No records found!"]);
                ConsoleExtension.CleanScreen("Press ENTER to continue.....");
            }
            var groupedShoes = result.Value!;
            var tableProperties = new[] { "Id", "Brand", "Model", "Size", "Price", "Sport", "Genre", "Release date" };
            ConsoleExtension.ShowTable(tableProperties, groupedShoes);
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
            return;
        }

        private static void DeleteSportShoe(ISportShoeService sportShoeService)
        {
            Console.Clear();
            Console.WriteLine("Delete sport shoes");
            ShowSportShoes(sportShoeService);
            var sportShoeIds = sportShoeService.GetSportShoeIds().Value!;
            var sportShoeIdSelected = ConsoleExtension.ReadIntOption("Select an shoes id: ", sportShoeIds);
            var sportShoeResult = sportShoeService.GetById(sportShoeIdSelected);
            if (sportShoeResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(sportShoeResult.Errors);
                return;
            }
            var sportShoeToDelete = sportShoeResult.Value!;
            var optionSelected = ConsoleExtension.ReadIntOption($"Are you sure to delete {sportShoeToDelete.Model}?: ", ["Yes", "No"]);
            if (optionSelected == 1)
            {
                ConsoleExtension.CleanScreen("Delete canceled by user!\nPress ENTER to continue....");
                return;
            }
            var result = sportShoeService.Delete(sportShoeIdSelected);
            if (result.IsFailure)
            {
                ConsoleExtension.ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Sport shoes deleted succesfully!");
            }
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
        }

        private static void UpdateSportShoes(ISportShoeService sportShoeService,
                                             ISportService sportService,
                                             IBrandService brandService,
                                             ISizeService sizeService,
                                             IGenreService genreService)
        {
            Console.Clear();
            Console.WriteLine("Update sport shoes");
            ShowSportShoes(sportShoeService);
            var sportShoeIds = sportShoeService.GetSportShoeIds().Value!;
            var sportShoeIdSelected = ConsoleExtension.ReadIntOption("Select an shoes id: ", sportShoeIds);
            var sportShoeResult = sportShoeService.GetSportShoeForUpdate(sportShoeIdSelected);
            if (sportShoeResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(sportShoeResult.Errors);
                return;
            }
            var sportShoeToUpdate = sportShoeResult.Value!;
            var optionSelected = ConsoleExtension.ReadIntOption($"Are you sure to update {sportShoeToUpdate.Model}?: ", ["Yes", "No"]);
            if (optionSelected == 1)
            {
                ConsoleExtension.CleanScreen("Delete canceled by user!\nPress ENTER to continue....");
                return;
            }
            ShowBrands(brandService);
            var brandIds = brandService.GetBrandIds().Value!;
            var brandIdSelected = ConsoleExtension.ReadIntOption("Select an brand id: ", brandIds);
            var model = ConsoleExtension.ReadString("Model: ");
            var price = ConsoleExtension.ReadDecimal("Price: $");
            ShowSports(sportService);
            var sportIds = sportService.GetSportIds().Value!;
            var sportIdSelected = ConsoleExtension.ReadIntOption("Select an sport id: ", sportIds);
            ShowSizes(sizeService);
            var sizeIds = sizeService.GetSizesIds().Value!;
            var sizeIdSelected = ConsoleExtension.ReadIntOption("Select an size id: ", sizeIds);
            ShowGenres(genreService);
            var genresIds = genreService.GetGenresIds().Value!;
            var genreIdSelected = ConsoleExtension.ReadIntOption("Select an genre id: ", genresIds);
            var releaseDate = DateTime.Parse(Console.ReadLine()!);

            sportShoeToUpdate.Model = model;
            sportShoeToUpdate.Price = price;
            sportShoeToUpdate.ReleaseDate = releaseDate;
            sportShoeToUpdate.BrandId = brandIdSelected;
            sportShoeToUpdate.SportId = sportIdSelected;
            sportShoeToUpdate.SizeId = sizeIdSelected;
            sportShoeToUpdate.GenreId = genreIdSelected;

            var result = sportShoeService.Update(sportShoeToUpdate);
            if (result.IsFailure)
            {
                ConsoleExtension.ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Sport shoes updated succesfully!");
            }
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
        }

        private static void AddSportShoes(ISportShoeService sportShoeService,
                                          ISportService sportService,
                                          IBrandService brandService,
                                          ISizeService sizeService,
                                          IGenreService genreService)
        {
            string m = "To add a new sport shoes, please enter the details....";
            clear(m);
            ShowBrands(brandService);
            var brandIds = brandService.GetBrandIds().Value!;
            var brandIdSelected = ConsoleExtension.ReadIntOption("Select an brand id: ", brandIds);
            clear(m);
            var model = ConsoleExtension.ReadString("Model: ");
            clear(m);
            var price = ConsoleExtension.ReadDecimal("Price: $");
            clear(m);
            ShowSports(sportService);
            var sportIds = sportService.GetSportIds().Value!;
            var sportIdSelected = ConsoleExtension.ReadIntOption("Select an sport id: ", sportIds);
            clear(m);
            ShowSizes(sizeService);
            var sizeIds = sizeService.GetSizesIds().Value!;
            var sizeIdSelected = ConsoleExtension.ReadIntOption("Select an size id: ", sizeIds);
            clear(m);
            ShowGenres(genreService);
            var genresIds = genreService.GetGenresIds().Value!;
            var genreIdSelected = ConsoleExtension.ReadIntOption("Select an genre id: ", genresIds);
            clear(m);
            Console.Write("Release date: ");
            var releaseDate = DateTime.Parse(Console.ReadLine()!);

            var newSportShoeDto = new SportShoeCreateDto
            {
                Model = model,
                Price = price,
                ReleaseDate = releaseDate,
                BrandId = brandIdSelected,
                SportId = sportIdSelected,
                SizeId = sizeIdSelected,
                GenreId = genreIdSelected
            };
            var result = sportShoeService.Add(newSportShoeDto);
            if (result.IsFailure)
            {
                ConsoleExtension.ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Sport shoes added succesfully!");
            }
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
        }

        private static void clear(string v)
        {
            Console.Clear();
            Console.WriteLine(v);
        }

        private static void ShowGenres(IGenreService genreService)
        {
            var genreResult = genreService.GetAll();
            if (genreResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(genreResult.Errors);
                return;
            }
            var genresList = genreResult.Value!;
            var tableProperties = new[] { "Id", "Genre" };
            ConsoleExtension.ShowTable(tableProperties, genresList);
        }

        private static void SportShoesList(ISportShoeService sportShoeService)
        {
            Console.Clear();
            Console.WriteLine("Sport shoes list");
            ShowSportShoes(sportShoeService);
            ConsoleExtension.CleanScreen("Press ENTER to continue....");
        }

        private static void ShowSportShoes(ISportShoeService sportShoeService, SportShoeOrderBy? orderBy = null)
        {
            Result<List<SportShoeListDto>> sportShoesResult;
            if (orderBy is null)
            {
                sportShoesResult = sportShoeService.GetAll();
            }
            else
            {
                sportShoesResult = sportShoeService.GetSportShoeOrdered(orderBy);
            }


            if (sportShoesResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(sportShoesResult.Errors);
                return;
            }
            var sportShoesList = sportShoesResult.Value!;
            var tableProperties = new[] { "Id", "Brand", "Model", "Size", "Price", "Sport", "Genre", "Release date" };
            ConsoleExtension.ShowTable(tableProperties, sportShoesList);
        }
        #endregion


        #region SizeMenu
        private static void SizesMenu()
        {
            using (var scoped = serviceProvider.CreateScope())
            {
                var sizeService = scoped.ServiceProvider.GetRequiredService<ISizeService>();
                do
                {
                    Console.Clear();
                    Console.WriteLine("Size Manager-----Size menu");
                    string[] options = ["Size list",
                                        "Update sport",
                                        "Exit"];
                    var optionSelected = ConsoleExtension.ReadIntOption("Select any option: ", options);
                    switch (optionSelected)
                    {
                        case 0:
                            SizeList(sizeService);
                            break;
                        case 1:
                            UpdateSize(sizeService);
                            break;
                        case 2:
                            Console.WriteLine("Returning to the main menu....");
                            ConsoleExtension.CleanScreen();
                            return;
                    }
                } while (true);
            }
        }

        private static void UpdateSize(ISizeService sizeService)
        {
            Console.Clear();
            Console.WriteLine("Update an size!");
            ShowSizes(sizeService);
            var ids = sizeService.GetSizesIds().Value!;
            var idSelected = ConsoleExtension.ReadIntOption("Select an ID to update: ", ids);
            var sizeResult = sizeService.GetSizeForUpdate(idSelected);
            if (sizeResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(sizeResult.Errors);
                return;
            }
            var sizeToUpdate = sizeResult.Value!;
            Console.Clear();
            var optionSelected = ConsoleExtension.ReadIntOption($"Are you sure to update Size={sizeToUpdate.Number}?: ", ["Yes", "No"]);
            if (optionSelected == 1)
            {
                ConsoleExtension.CleanScreen("Update canceled by user!\nPress ENTER to continue....");
                return;
            }
            var newNumber = ConsoleExtension.ReadDecimal("New size: ");
            optionSelected = ConsoleExtension.ReadIntOption("Is active?: ", ["Yes", "No"]);
            var isActive = optionSelected == 0 ? true : false;
            sizeToUpdate.Number = newNumber;
            sizeToUpdate.IsActive = isActive;
            var result = sizeService.Update(sizeToUpdate);
            if (result.IsFailure)
            {
                ConsoleExtension.ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Size succesfully updated!");
            }
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
        }

        private static void SizeList(ISizeService sizeService)
        {
            Console.Clear();
            Console.WriteLine("Sizes list");
            ShowSizes(sizeService);
            ConsoleExtension.CleanScreen("Press ENTER to continue....");
        }

        private static void ShowSizes(ISizeService sizeService)
        {
            var sizeResult = sizeService.GetAll();
            if (sizeResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(sizeResult.Errors);
                return;
            }
            var sizeList = sizeResult.Value!;
            var tableProperties = new[] { "Id", "Size" };
            ConsoleExtension.ShowTable(tableProperties, sizeList);
        }
        #endregion

        #region SportMenu
        private static void SportsMenu()
        {
            using (var scoped = serviceProvider.CreateScope())
            {
                var sportService = scoped.ServiceProvider.GetRequiredService<ISportService>();
                do
                {
                    Console.Clear();
                    Console.WriteLine("Sports Manager-----Sports menu");
                    string[] options = ["Sport list",
                                        "Add sport",
                                        "Update sport",
                                        "Delete sport",
                                        "Exit"];
                    var optionSelected = ConsoleExtension.ReadIntOption("Select any option: ", options);
                    switch (optionSelected)
                    {
                        case 0:
                            SportList(sportService);
                            break;
                        case 1:
                            AddSport(sportService);
                            break;
                        case 2:
                            UpdateSport(sportService);
                            break;
                        case 3:
                            DeleteSport(sportService);
                            break;
                        case 4:
                            Console.WriteLine("Returning to the main menu....");
                            ConsoleExtension.CleanScreen();
                            return;
                    }
                } while (true);
            }
        }

        private static void DeleteSport(ISportService sportService)
        {
            Console.Clear();
            Console.WriteLine("Delete sport");
            ShowSports(sportService);
            var ids = sportService.GetSportIds().Value!;
            var idSelected = ConsoleExtension.ReadIntOption("Select an ID to delete: ", ids);
            var sportResult = sportService.GetById(idSelected);
            if (sportResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(sportResult.Errors);
                return;
            }
            var sportToDelete = sportResult.Value!;
            Console.Clear();
            var optionSelected = ConsoleExtension.ReadIntOption($"Are you sure to delete {sportToDelete.SportName}?: ", ["Yes", "No"]);
            if (optionSelected == 1)
            {
                ConsoleExtension.CleanScreen("Delete canceled by user!\nPress ENTER to continue....");
                return;
            }
            var result = sportService.Delete(idSelected);
            if (result.IsFailure)
            {
                ConsoleExtension.ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Sport deleted succesfully!");
            }
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
        }

        private static void UpdateSport(ISportService sportService)
        {
            Console.Clear();
            Console.WriteLine("Update an sport!");
            ShowSports(sportService);
            var ids = sportService.GetSportIds().Value!;
            var idSelected = ConsoleExtension.ReadIntOption("Select an ID to update: ", ids);
            var sportResult = sportService.GetSportForUpdate(idSelected);
            if (sportResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(sportResult.Errors);
                return;
            }
            var sportToUpdate = sportResult.Value!;
            Console.Clear();
            var optionSelected = ConsoleExtension.ReadIntOption($"Are you sure to update {sportToUpdate.SportName}?: ", ["Yes", "No"]);
            if (optionSelected == 1)
            {
                ConsoleExtension.CleanScreen("Update canceled by user!\nPress ENTER to continue....");
                return;
            }
            var newSportName = ConsoleExtension.ReadString("New sport name: ");
            optionSelected = ConsoleExtension.ReadIntOption("Is active?: ", ["Yes", "No"]);
            var isActive = optionSelected == 0 ? true : false;
            sportToUpdate.SportName = string.IsNullOrEmpty(newSportName) ? sportToUpdate.SportName : newSportName;
            sportToUpdate.IsActive = isActive;
            var result = sportService.Update(sportToUpdate);
            if (result.IsFailure)
            {
                ConsoleExtension.ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Sport succesfully updated!");
            }
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
        }

        private static void AddSport(ISportService sportService)
        {
            Console.Clear();
            Console.WriteLine("To add a new sport, please enter the details....");
            var sportName = ConsoleExtension.ReadString("Sport name: ");
            var sportCreateDto = new SportCreateDto
            {
                SportName = sportName
            };
            var result = sportService.Add(sportCreateDto);
            if (result.IsFailure)
            {
                ConsoleExtension.ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Sport added succesfully!");
            }
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
        }

        private static void SportList(ISportService sportService)
        {
            Console.Clear();
            Console.WriteLine("Sports list");
            ShowSports(sportService);
            ConsoleExtension.CleanScreen("Press ENTER to continue....");
        }

        private static void ShowSports(ISportService sportService)
        {
            var sportResult = sportService.GetAll();
            if (sportResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(sportResult.Errors);
                return;
            }
            var sportList = sportResult.Value!;
            var tableProperties = new[] { "Id", "Sport" };
            ConsoleExtension.ShowTable(tableProperties, sportList);
        }
        #endregion

        #region BrandMenu
        private static void BrandsMenu()
        {
            using (var scoped = serviceProvider.CreateScope())
            {
                var brandService = scoped.ServiceProvider.GetRequiredService<IBrandService>();
                do
                {
                    Console.Clear();
                    Console.WriteLine("Brands Manager-----brands menu");
                    string[] options = ["Brand list",
                                        "Add brand",
                                        "Update brand",
                                        "Delete brand",
                                        "Exit"];
                    var optionSelected = ConsoleExtension.ReadIntOption("Select any option: ", options);
                    switch (optionSelected)
                    {
                        case 0:
                            BrandList(brandService);
                            break;
                        case 1:
                            AddBrand(brandService);
                            break;
                        case 2:
                            UpdateBrands(brandService);
                            break;
                        case 3:
                            DeleteBrand(brandService);
                            break;
                        case 4:
                            Console.WriteLine("Returning to the main menu....");
                            ConsoleExtension.CleanScreen();
                            return;
                    }
                } while (true);
            }
        }

        private static void DeleteBrand(IBrandService brandService)
        {
            Console.Clear();
            Console.WriteLine("Delete brand");
            ShowBrands(brandService);
            var ids = brandService.GetBrandIds().Value!;
            var id = ConsoleExtension.ReadIntOption("Select an ID to delete: ", ids);
            var brandResult = brandService.GetById(id);
            if (brandResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(brandResult.Errors);
                return;
            }
            var brandToDelete = brandResult.Value!;
            Console.Clear();
            var optionSelected = ConsoleExtension.ReadIntOption($"Are you sure to delete {brandToDelete.BrandName}?: ", ["Yes", "No"]);
            if (optionSelected == 1)
            {
                ConsoleExtension.CleanScreen("Delete canceled by user!\nPress ENTER to continue....");
                return;
            }
            var result = brandService.Delete(id);
            if (result.IsFailure)
            {
                ConsoleExtension.ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Brand deleted succesfully!");
            }
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
        }

        private static void UpdateBrands(IBrandService brandService)
        {
            Console.Clear();
            Console.WriteLine("Update an brand!");
            ShowBrands(brandService);
            var ids = brandService.GetBrandIds().Value!;
            var id = ConsoleExtension.ReadIntOption("Select an ID to update: ", ids);
            var brandResult = brandService.GetBrandForUpdate(id);
            if (brandResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(brandResult.Errors);
                return;
            }
            var brandToUpdate = brandResult.Value!;
            Console.Clear();
            var optionSelected = ConsoleExtension.ReadIntOption($"Are you sure to update {brandToUpdate.BrandName}?: ", ["Yes", "No"]);
            if (optionSelected == 1)
            {
                ConsoleExtension.CleanScreen("Update canceled by user!\nPress ENTER to continue....");
                return;
            }
            var newBrandName = ConsoleExtension.ReadString("New brand name: ");
            var newCountry = ConsoleExtension.ReadString("New country: ");
            optionSelected = ConsoleExtension.ReadIntOption("Is active?: ", ["Yes", "No"]);
            var isActive = optionSelected == 0 ? true : false;
            brandToUpdate.BrandName = string.IsNullOrEmpty(newBrandName) ? brandToUpdate.BrandName : newBrandName;
            brandToUpdate.Country = string.IsNullOrEmpty(newBrandName) ? brandToUpdate.Country : newCountry;
            brandToUpdate.IsActive = isActive;
            var result = brandService.Update(brandToUpdate);
            if (result.IsFailure)
            {
                ConsoleExtension.ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Brand succesfully updated!");
            }
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
        }

        private static void AddBrand(IBrandService brandService)
        {
            Console.Clear();
            Console.WriteLine("To add a new brand, please enter the details....");
            var brandName = ConsoleExtension.ReadString("Brand name: ");
            var country = ConsoleExtension.ReadString("Country: ");
            var brandCreateDto = new BrandCreateDto
            {
                BrandName = brandName,
                Country = country
            };
            var result = brandService.Add(brandCreateDto);
            if (result.IsFailure)
            {
                ConsoleExtension.ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Brand added succesfully!");
            }
            ConsoleExtension.CleanScreen("Press ENTER to continue.....");
        }

        private static void BrandList(IBrandService brandService)
        {
            Console.Clear();
            Console.WriteLine("Brands list");
            ShowBrands(brandService);
            ConsoleExtension.CleanScreen("Press ENTER to continue....");
        }

        private static void ShowBrands(IBrandService brandService)
        {
            var brandResult = brandService.GetAll();
            if (brandResult.IsFailure)
            {
                ConsoleExtension.ShowErrors(brandResult.Errors);
                return;
            }
            var brandList = brandResult.Value!;
            var tableProperties = new[] { "Id", "Brand", "Country" };
            ConsoleExtension.ShowTable(tableProperties, brandList);
        }
        #endregion
    }
}
