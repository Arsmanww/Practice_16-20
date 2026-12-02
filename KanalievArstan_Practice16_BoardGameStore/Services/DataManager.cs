using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;

namespace KanalievArstan_Practice16_BoardGameStore.Service
{
    internal static class DataManager
    {
        // настройки сериализатора
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions()
        {
            WriteIndented = true, // делает JSON красивым (с отступами)
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // позволяет использовать кириллицу
        };

        public static void SaveData<T>(IEnumerable<T> data, string path)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(data, _options); // превращает список объектов в строку
                File.WriteAllText(path, jsonString);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения файла " + ex.Message);
            }
        }

        public static IEnumerable<T> LoadData<T>(string path)
        {
            try
            {
                // если нет файла сохранения - то возвращаем пустой список
                if (!File.Exists(path))
                    return new List<T>();

                string jsonString = File.ReadAllText(path);
                var data = JsonSerializer.Deserialize<List<T>>(jsonString, _options);

                return data ?? new List<T>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных {path}");
                return new List<T>();
            }
        }
    }
}