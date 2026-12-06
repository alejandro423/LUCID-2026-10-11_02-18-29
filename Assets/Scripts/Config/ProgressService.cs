using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public string version = "1";
    public bool hayPartida;
    public string capituloActualId = "";
    public List<string> capitulosCompletados = new List<string>();
    public List<string> recuerdos = new List<string>();
    public List<string> finalesVistos = new List<string>();
    public string escenaCheckpoint = "";
    public float tiempoJugado;
}

/// <summary>
/// Guardado y progreso del jugador en un JSON legible.
/// No usa PlayerPrefs para el progreso: así se puede borrar o editar a mano.
/// </summary>
public static class ProgressService
{
    private const string NombreArchivo = "lucid_save.json";
    private static SaveData datos;

    public static string Ruta
    {
        get { return Path.Combine(Application.persistentDataPath, NombreArchivo); }
    }

    public static SaveData Datos
    {
        get
        {
            if (datos == null)
                Cargar();

            return datos;
        }
    }

    public static bool TienePartida
    {
        get
        {
            return Datos.hayPartida && !string.IsNullOrEmpty(Datos.capituloActualId);
        }
    }

    public static void Cargar()
    {
        datos = null;

        try
        {
            if (File.Exists(Ruta))
            {
                string json = File.ReadAllText(Ruta);
                datos = JsonUtility.FromJson<SaveData>(json);
            }
        }
        catch (Exception excepcion)
        {
            Debug.LogWarning("ProgressService: no se pudo leer la partida. " + excepcion.Message);
        }

        if (datos == null)
            datos = new SaveData();

        if (datos.capitulosCompletados == null)
            datos.capitulosCompletados = new List<string>();
        if (datos.recuerdos == null)
            datos.recuerdos = new List<string>();
        if (datos.finalesVistos == null)
            datos.finalesVistos = new List<string>();
    }

    public static void Guardar()
    {
        try
        {
            string directorio = Path.GetDirectoryName(Ruta);

            if (!string.IsNullOrEmpty(directorio) && !Directory.Exists(directorio))
                Directory.CreateDirectory(directorio);

            string json = JsonUtility.ToJson(Datos, true);
            File.WriteAllText(Ruta, json);
        }
        catch (Exception excepcion)
        {
            Debug.LogError("ProgressService: no se pudo guardar la partida. " + excepcion.Message);
        }
    }

    public static void NuevaPartida(GameConfig config)
    {
        datos = new SaveData();
        datos.hayPartida = true;
        datos.capituloActualId = config != null && config.PrimerCapitulo != null
            ? config.PrimerCapitulo.id
            : "";
        Guardar();
    }

    public static void MarcarCompletado(ChapterDefinition capitulo, GameConfig config)
    {
        if (capitulo == null)
            return;

        if (!Datos.capitulosCompletados.Contains(capitulo.id))
            Datos.capitulosCompletados.Add(capitulo.id);

        ChapterDefinition siguiente = config != null ? config.SiguienteDe(capitulo) : null;
        Datos.capituloActualId = siguiente != null ? siguiente.id : capitulo.id;
        Datos.escenaCheckpoint = "";
        Guardar();
    }

    public static bool EstaCompletado(string idCapitulo)
    {
        return !string.IsNullOrEmpty(idCapitulo) && Datos.capitulosCompletados.Contains(idCapitulo);
    }

    public static bool EstaDesbloqueado(ChapterDefinition capitulo, GameConfig config)
    {
        if (capitulo == null || config == null)
            return false;

        // ayuda de tajo a nostalgia,despertar,pulso,insomnio,mecanismos,el-ojo

        if (capitulo.id == "mecanismos")
            return true;

        if (capitulo.desbloqueadoAlInicio)
            return true;

        int indice = config.IndiceDe(capitulo);
        if (indice <= 0)
            return true;

        ChapterDefinition anterior = config.capitulos[indice - 1];

        //return true; para desbloquear todos los capítulos sin importar el progreso

        return anterior != null && EstaCompletado(anterior.id);
    }

    public static ChapterDefinition CapituloActual(GameConfig config)
    {
        if (config == null)
            return null;

        ChapterDefinition capitulo = config.CapituloPorId(Datos.capituloActualId);
        return capitulo != null ? capitulo : config.PrimerCapitulo;
    }

    public static void MarcarRecuerdo(string idRecuerdo)
    {
        if (string.IsNullOrEmpty(idRecuerdo))
            return;

        if (!Datos.recuerdos.Contains(idRecuerdo))
        {
            Datos.recuerdos.Add(idRecuerdo);
            Guardar();
        }
    }

    public static void RegistrarFinal(string idFinal)
    {
        if (string.IsNullOrEmpty(idFinal))
            return;

        if (!Datos.finalesVistos.Contains(idFinal))
        {
            Datos.finalesVistos.Add(idFinal);
            Guardar();
        }
    }

    public static void BorrarPartida()
    {
        datos = new SaveData();

        try
        {
            if (File.Exists(Ruta))
                File.Delete(Ruta);
        }
        catch (Exception excepcion)
        {
            Debug.LogWarning("ProgressService: no se pudo borrar la partida. " + excepcion.Message);
        }
    }
}
