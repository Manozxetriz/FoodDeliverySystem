using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.Models;
using GlobalEntityLayer.ViewModels.AccountViewModel;
using GlobalEntityLayer.ViewModels.AdminViewModel;
using GlobalEntityLayer.ViewModels.DriverVM;
using GlobalEntityLayer.ViewModels.RestaurantViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FoodDeliverySystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRestaurantService _restaurantService;
        private readonly IUserService _userService;
        private readonly IDriverManagementService _driverManagementService;
        private readonly IAdminService _adminService;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            IRestaurantService restaurantService,
            IUserService userService,
            IDriverManagementService driverManagementService,
            IAdminService adminService)
        {
            _userManager = userManager;
            _restaurantService = restaurantService;
            _userService = userService;
            _driverManagementService = driverManagementService;
            _adminService = adminService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var users = await _userManager.GetUsersInRoleAsync("Restaurant");
                var restaurants = await _restaurantService.GetAllRestaurantsAsync();
                var drivers = await _driverManagementService.GetAllDriversAsync();
                var metrics = await _adminService.GetDashboardMetricsAsync();

                var vm = new AdminIndexVM
                {
                    RestaurantUsers = users.ToList(),
                    Restaurants = restaurants,
                    Drivers = drivers,
                    Metrics = metrics
                };

                return View(vm);
            }
            catch (Exception)
            {
                TempData["Error"] = "Failed to load data.";
                return RedirectToAction("Error", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ToggleRestaurantStatus(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null) return NotFound();

                user.LockoutEnd = user.LockoutEnd == null ? DateTimeOffset.MaxValue : null;
                await _userManager.UpdateAsync(user);

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to update restaurant user status.";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> CreateRestaurantUser()
        {
            try
            {
                var model = new CreateRestaurantUserVM
                {
                    Restaurants = await GetRestaurantSelectListAsync()
                };
                return View(model);
            }
            catch (Exception)
            {
                TempData["Error"] = "Failed to load restaurant list.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateRestaurantUser(CreateRestaurantUserVM createusermodel)
        {
            if (!ModelState.IsValid)
            {
                createusermodel.Restaurants = await GetRestaurantSelectListAsync();
                return View(createusermodel);
            }

            try
            {
                var user = new ApplicationUser
                {
                    UserName = createusermodel.Email,
                    Email = createusermodel.Email
                };

                var result = await _userManager.CreateAsync(user, createusermodel.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Restaurant");

                    if (createusermodel.RestaurantId.HasValue)
                    {
                        await _restaurantService.AssignUserToRestaurantAsync(user.Id, createusermodel.RestaurantId.Value);
                    }

                    TempData["SuccessMessage"] = "Restaurant user created successfully.";
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "An error occurred while creating the restaurant user.");
            }

            createusermodel.Restaurants = await GetRestaurantSelectListAsync();
            return View(createusermodel);
        }

        private async Task<List<SelectListItem>> GetRestaurantSelectListAsync()
        {
            try
            {
                var restaurants = await _restaurantService.GetAllRestaurantsAsync();
                return restaurants.Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                }).ToList();
            }
            catch
            {
                return new List<SelectListItem>();
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                if (user == null) return NotFound();

                var success = await _userService.DeleteUserAsync(user);
                if (!success)
                {
                    ModelState.AddModelError("", "Failed to delete user.");
                    return RedirectToAction("Index");
                }

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while deleting the user.";
                return RedirectToAction("Index");
            }
        }

        // GET: Admin/Restaurants
        [HttpGet]
        public async Task<IActionResult> Restaurants()
        {
            var restaurants = await _restaurantService.GetAllRestaurantsAsync();
            return View(restaurants); 
        }

        // GET: Admin/CreateRestaurant
        [HttpGet]
        public IActionResult CreateRestaurant()
        {
            return View(new CreateRestaurantVM());
        }

        // POST: Admin/CreateRestaurant
        [HttpPost]
        public async Task<IActionResult> CreateRestaurant(CreateRestaurantVM createrestaurantvm)
        {
            if (!ModelState.IsValid)
                return View(createrestaurantvm);

            var restaurant = new Restaurant
            {
                Name = createrestaurantvm.Name
            };

            await _restaurantService.CreateRestaurantAsync(restaurant);
            TempData["SuccessMessage"] = "Restaurant created successfully.";
            return RedirectToAction("Index");
        }

        // GET: Admin/EditRestaurant/5
        [HttpGet]
        public async Task<IActionResult> EditRestaurant(int id)
        {
            var restaurant = await _restaurantService.GetRestaurantByIdAsync(id);
            if (restaurant == null) return NotFound();

            var vm = new EditRestaurantVM
            {
                Id = restaurant.Id,
                Name = restaurant.Name,
                UserId = restaurant.UserId
            };

            return View(vm);
        }

        // POST: Admin/EditRestaurant/5
        [HttpPost]
        public async Task<IActionResult> EditRestaurant(EditRestaurantVM editrestaurantvm)
        {
            if (!ModelState.IsValid)
                return View(editrestaurantvm);

            var restaurant = await _restaurantService.GetRestaurantByIdAsync(editrestaurantvm.Id);
            if (restaurant == null) return NotFound();

            restaurant.Name = editrestaurantvm.Name;
            restaurant.UserId = editrestaurantvm.UserId;

            await _restaurantService.UpdateRestaurantAsync(restaurant);
            TempData["SuccessMessage"] = "Restaurant updated successfully.";
            return RedirectToAction("Index");
        }

        // GET: Admin/DeleteRestaurant/5
        [HttpGet]
        public async Task<IActionResult> DeleteRestaurant(int id)
        {
            var restaurant = await _restaurantService.GetRestaurantByIdAsync(id);
            if (restaurant == null) return NotFound();

            return View(restaurant);
        }

        // Admin/Driver
        [HttpGet]
        public async Task<IActionResult> Drivers()
        {
            var drivers = await _driverManagementService.GetAllDriversAsync();
            return View(drivers);
        }
        [HttpGet]
        public IActionResult CreateDriverUser()
        {
            return View(new CreateDriverUserVM());
        }

        [HttpPost]
        public async Task<IActionResult> CreateDriverUser(CreateDriverUserVM createdrivermodel)
        {
            if (!ModelState.IsValid) return View(createdrivermodel);

            var user = new ApplicationUser
            {
                UserName = createdrivermodel.Email,
                Email = createdrivermodel.Email,
                PhoneNumber = createdrivermodel.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, createdrivermodel.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(createdrivermodel);
            }

            await _userManager.AddToRoleAsync(user, "Driver");

            var driver = new Driver
            {
                ApplicationUserId = user.Id,
                FullName = createdrivermodel.FullName,
                PhoneNumber = createdrivermodel.PhoneNumber,
                VehicleNumber = createdrivermodel.VehicleNumber,
                IsAvailable = true
            };

            await _driverManagementService.CreateDriverAsync(driver);

            TempData["SuccessMessage"] = "Driver account created successfully.";
            return RedirectToAction("Index");
        }

        // Delete
        [HttpPost]
        public async Task<IActionResult> DeleteDriver(int id)
        {
            try
            {
                var driver = await _driverManagementService.GetDriverByIdAsync(id);
                if (driver == null) return NotFound();

                await _driverManagementService.DeleteDriverAsync(driver);
                TempData["SuccessMessage"] = "Driver deleted successfully.";
                return RedirectToAction("Index"); 
            }
            catch (Exception)
            {
                TempData["Error"] = "Failed to delete driver.";
                return RedirectToAction("Index");
            }
        }

    }
}
