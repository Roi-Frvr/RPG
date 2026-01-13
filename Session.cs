using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
using RPG.Data;

namespace RPG {
  public class Session {
    private static Session? _instans;
    public static Session Instans => _instans ??= new Session();

    public event Action? VidFörändring;
    private readonly Random _random = new Random();

    public int NuvarandeHälsa { get; private set; }
    public int MaxHälsa { get; private set; }
    public List<string> Ryggsäck { get; private set; }
    public List<Föremål> FöremålsDatabas { get; private set; }
    public List<string> SpelLogg { get; private set; }
    public Dictionary<string, string> DialogDatabas { get; private set; }

    private Session() {
      SpelLogg = new List<string>();
      Ryggsäck = new List<string>();
      FöremålsDatabas = new List<Föremål>();
      DialogDatabas = new Dictionary<string, string>();

      MaxHälsa = 100;

      LaddaData();
      Återställ(); 
    }

    private void LaddaData() {
      try {
        string basMapp = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        string itemPath = Path.Combine(basMapp, "foremal.json");
        if (File.Exists(itemPath)) {
          string json = File.ReadAllText(itemPath);
          FöremålsDatabas = JsonSerializer.Deserialize<List<Föremål>>(json) ?? new List<Föremål>();
        }

        string dialogPath = Path.Combine(basMapp, "dialog.json");
        if (File.Exists(dialogPath)) {
          string json = File.ReadAllText(dialogPath);
          DialogDatabas = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
        }
      } catch {
        // Om laddning misslyckas har vi redan initierat tomma listor i konstruktorn
      }
    }

    public void Återställ() {
      NuvarandeHälsa = MaxHälsa;

      Ryggsäck.Clear();
      Ryggsäck.Add("Svärd");
      Ryggsäck.Add("Fackla");
      Ryggsäck.Add("Liten Hälsodryck");

      SpelLogg.Clear();
      SkrivTillKonsol("INTRO");

      VidFörändring?.Invoke();
    }

    public string HämtaBeskrivningFrånDatabas(string namn) {
      var sak = FöremålsDatabas.FirstOrDefault(f => f.Namn == namn);
      return sak?.Beskrivning ?? "Föremål utan beskrivning";
    }

    public void SkrivTillKonsol(string nyckel, params object[] args) {
      string textAttVisa = nyckel;

      if (DialogDatabas.ContainsKey(nyckel)) {
        textAttVisa = string.Format(DialogDatabas[nyckel], args);
      }

      SpelLogg.Add(textAttVisa);

      if (SpelLogg.Count > 50) 
        SpelLogg.RemoveAt(0);

      VidFörändring?.Invoke();
    }

    public void TaSkada(int skada) {
      NuvarandeHälsa -= skada;
      if (NuvarandeHälsa < 0) NuvarandeHälsa = 0;

      if (NuvarandeHälsa == 0)
        SkrivTillKonsol("DÖD");
      else
        SkrivTillKonsol("SKADA", skada);
    }

    public void Hela(int låg, int hög) {
      int mängd = _random.Next(låg, hög);
      NuvarandeHälsa += mängd;

      if (NuvarandeHälsa > MaxHälsa) NuvarandeHälsa = MaxHälsa;

      SkrivTillKonsol("HELA", mängd);
    }

    public void AnvändFöremål(string föremålsNamn) {
      if (!Ryggsäck.Contains(föremålsNamn)) return;

      bool förbrukad = false;

      switch (föremålsNamn) {
        case "Liten Hälsodryck":
        case "Liten hälsodryck": // Hantera slarvig casing
          Hela(10, 20);
          förbrukad = true;
          break;

        case "Fackla":
          SkrivTillKonsol("FACKLA");
          break;

        case "Svärd":
          SkrivTillKonsol("SVÄRD");
          break;

        default:
          SkrivTillKonsol("OKÄNT", föremålsNamn);
          break;
      }

      if (förbrukad) {
        Ryggsäck.Remove(föremålsNamn);
        VidFörändring?.Invoke();
      }
    }
  }
}
