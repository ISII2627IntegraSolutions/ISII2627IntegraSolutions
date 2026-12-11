// PRUEBA UNITARIA del SELECT del CU3: GetLibrosParaSubastar (LibroController)
// Hereda de AppForSEII4SqliteUT: cada prueba usa una base de datos SQLite en memoria nueva y vacía
// Estructura de cada prueba: Arrange (preparar), Act (llamar al método) y Assert (comprobar)
using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.LibroDTOs;

namespace AppForSEII.UT.LibroController_test
{
    // Pruebas del select del CU3: GetLibrosParaSubastar
    public class GetLibrosParaSubastar_test : AppForSEII4SqliteUT
    {
        // Constructor: mete los datos de prueba en la base de datos en memoria (se ejecuta antes de cada prueba)
        public GetLibrosParaSubastar_test()
        {
            // Libro necesita un género y una editorial (relaciones obligatorias)
            var genero = new Genero(1, "Novela", new List<Libro>());
            var alfaguara = new Editorial(1, "Alfaguara", new List<Libro>());
            var salamandra = new Editorial(2, "Salamandra", new List<Libro>());

            // Dos libros con stock
            var libro1 = new Libro("Cien años de soledad", "Gabriel García Márquez", new DateTime(1967, 5, 30), 19.95m, 12);
            libro1.Id = 1;
            libro1.TipoLibro = "Tapa dura";
            libro1.Editorial = alfaguara;
            libro1.Genero = genero;

            var libro2 = new Libro("El nombre del viento", "Patrick Rothfuss", new DateTime(2007, 3, 27), 24.90m, 8);
            libro2.Id = 2;
            libro2.TipoLibro = "Tapa blanda";
            libro2.Editorial = salamandra;
            libro2.Genero = genero;

            // Libro sin stock: no debe salir nunca
            var libro3 = new Libro("It", "Stephen King", new DateTime(1986, 9, 15), 18.00m, 0);
            libro3.Id = 3;
            libro3.TipoLibro = "Bolsillo";
            libro3.Editorial = alfaguara;
            libro3.Genero = genero;

            // MODIFICAR: si un caso nuevo necesita otro libro (p. ej. para un filtro nuevo), se crea igual que estos
            // (constructor, Id, TipoLibro, Editorial y Genero) y se añade también en el AddRange de abajo

            // Se añaden al contexto y se guardan en la base de datos en memoria
            _context.Generos.Add(genero);
            _context.Editoriales.AddRange(alfaguara, salamandra);
            _context.Libros.AddRange(libro1, libro2, libro3);
            _context.SaveChanges();
        }

        // Casos: (filtro título, filtro editorial, libros que se esperan)
        // MemberData: cada object[] de la lista es una ejecución de la prueba con esos parámetros
        // MODIFICAR: si en el examen añades un filtro al select, añade aquí un caso nuevo con ese filtro
        public static IEnumerable<object?[]> TestCasesFor_GetLibrosParaSubastar_OK()
        {
            // Lo que debería devolver el controlador para cada libro con stock
            var libroDTO1 = new LibroParaSubastarDTO(1, "Cien años de soledad", "Alfaguara", "Gabriel García Márquez", "Tapa dura");
            var libroDTO2 = new LibroParaSubastarDTO(2, "El nombre del viento", "Salamandra", "Patrick Rothfuss", "Tapa blanda");

            // Cada fila lleva los valores en el orden de los parámetros del método de prueba (titulo, editorial, lista)
            // La lista esperada va en el mismo orden que la devuelve el controlador (por título); si se añade un
            // parámetro al método, cada fila necesita un valor más en su sitio
            var allTests = new List<object?[]>
            {
                // Sin filtros: todos los libros con stock, ordenados por título
                new object?[] { null, null, new List<LibroParaSubastarDTO> { libroDTO1, libroDTO2 } },
                // Filtro por título
                new object?[] { "nombre", null, new List<LibroParaSubastarDTO> { libroDTO2 } },
                // Filtro por editorial (It es de Alfaguara pero no tiene stock)
                new object?[] { null, "Alfaguara", new List<LibroParaSubastarDTO> { libroDTO1 } },
                // El único libro que coincide no tiene stock: lista vacía
                new object?[] { "It", null, new List<LibroParaSubastarDTO>() }
            };

            return allTests;
        }

        // MODIFICAR: si el select pasa a devolver un BadRequest con un filtro incorrecto, ese caso no cabe en este
        // Theory (aquí siempre se espera un 200): va en una prueba aparte que llama al método con el filtro malo y
        // comprueba Assert.IsType<BadRequestObjectResult>(result) y que su .Value sea igual al mensaje esperado

        // [Theory] = la misma prueba se repite con cada caso de MemberData
        [Theory]
        [MemberData(nameof(TestCasesFor_GetLibrosParaSubastar_OK))]
        public async Task GetLibrosParaSubastar_OK_test(string? titulo, string? editorial, List<LibroParaSubastarDTO> expectedLibros)
        {
            // Arrange: logger falso (Mock) y el controlador con la base de datos en memoria
            var mock = new Mock<ILogger<LibroController>>();
            ILogger<LibroController> logger = mock.Object;
            var controller = new LibroController(_context, logger);

            // Act: se llama al método igual que lo haría la web
            var result = await controller.GetLibrosParaSubastar(titulo, editorial);

            // Assert: tiene que ser un 200 (OkObjectResult) con una lista de LibroParaSubastarDTO
            var okResult = Assert.IsType<OkObjectResult>(result);
            var actualLibros = Assert.IsType<List<LibroParaSubastarDTO>>(okResult.Value);
            // Assert.Equal compara las listas elemento a elemento usando el Equals del DTO
            Assert.Equal(expectedLibros, actualLibros);
        }
    }
}