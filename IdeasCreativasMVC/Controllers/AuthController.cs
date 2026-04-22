using IdeasCreativasMVC.Models;
using IdeasCreativasMVC.Services;
using IdeasCreativasMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IdeasCreativasMVC.Controllers;

public class AuthController : Controller
{
    private readonly DataService _data;

    public AuthController(DataService data)
    {
        _data = data;
    }

    // GET /auth/login
    public IActionResult Login()
    {
        if (HttpContext.Session.GetString("rol") is not null)
            return RedirectToAction("Dashboard", RolDashboard());

        return View(new LoginViewModel());
    }

    // POST /auth/login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        // Intentar como Profesor
        Profesor? prof = _data.GetProfesor(vm.Usuario);
        if (prof is not null && prof.Password == vm.Password)
        {
            HttpContext.Session.SetString("rol", "profesor");
            HttpContext.Session.SetString("nombre", prof.Nombre);
            HttpContext.Session.SetInt32("id", prof.Id);
            return RedirectToAction("Dashboard", "Profesor");
        }

        // Intentar como Alumno
        Alumno? alumno = _data.GetAlumnoByUsuario(vm.Usuario);
        if (alumno is not null && alumno.Password == vm.Password)
        {
            HttpContext.Session.SetString("rol", "alumno");
            HttpContext.Session.SetString("nombre", alumno.Nombre);
            HttpContext.Session.SetString("usuario", alumno.Usuario);
            HttpContext.Session.SetInt32("id", alumno.Id);
            return RedirectToAction("Dashboard", "Alumno");
        }

        ModelState.AddModelError(string.Empty, "Credenciales incorrectas.");
        return View(vm);
    }

    // GET /auth/registro
    public IActionResult Registro()
    {
        return View(new RegisterViewModel());
    }

    // POST /auth/registro
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Registro(RegisterViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        try
        {
            _data.RegisterAlumno(vm.Nombre, vm.Usuario, vm.Password);
            TempData["Exito"] = "Registro exitoso. Ahora puedes iniciar sesión.";
            return RedirectToAction("Login");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    // GET /auth/logout
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    private string RolDashboard() =>
        HttpContext.Session.GetString("rol") == "profesor" ? "Profesor" : "Alumno";
}
