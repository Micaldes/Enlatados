using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class DataLoader : IService
{
    private const string RUTA = "resultados.json";
    private List<int> _resultados = new List<int>();

    public void Initialize()
    {
        if (File.Exists(RUTA))
        {
            string json = File.ReadAllText(RUTA);

            _resultados = JsonSerializer.Deserialize<List<int>>(json)
                ?? new List<int>();
        }
    }

    public void GuardarResultado(int puntos)
    {
        _resultados.Add(puntos);

        string json = JsonSerializer.Serialize(_resultados);

        File.WriteAllText(RUTA, json);
    }

    public int GetUltimoResultado()
    {
        if (_resultados.Count == 0)
        {
            return 0;
        }

        return _resultados[_resultados.Count - 1];
    }

    public List<int> GetMejoresResultados()
    {
        return _resultados
            .OrderByDescending(puntos => puntos)
            .Take(5)
            .ToList();
    }
}
