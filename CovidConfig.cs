using System;
using System.IO;
using System.Text.Json;

public class ConfigData
{
    public string satuan_suhu { get; set; }
    public int batas_hari_demam { get; set; }
    public string pesan_ditolak { get; set; }
    public string pesan_diterima { get; set; }
}

public class CovidConfig
{
    public ConfigData config;

    public CovidConfig()
    {
        LoadConfig();
    }

    private void LoadConfig()
    {
        try
        {
            string json = File.ReadAllText("covid_config.json");
            config = JsonSerializer.Deserialize<ConfigData>(json);
        }
        catch
        {
            // DEFAULT VALUE
            config = new ConfigData
            {
                satuan_suhu = "celcius",
                batas_hari_demam = 14,
                pesan_ditolak = "Anda tidak diperbolehkan masuk ke dalam gedung ini",
                pesan_diterima = "Anda dipersilahkan untuk masuk ke dalam gedung ini"
            };
        }
    }

    public void UbahSatuan()
    {
        if (config.satuan_suhu.ToLower() == "celcius")
            config.satuan_suhu = "fahrenheit";
        else
            config.satuan_suhu = "celcius";
    }
}