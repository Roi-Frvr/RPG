using Terminal.Gui;
using System;
using System.Linq;

namespace RPG {
  public class Fönster : Window {
    private TextView dialogText;
    private Label hälsoMätare;
    private TextView föremålsBeskrivning;
    private ListView föremålsLista;

    public Fönster() : base(null) {
      X = 0; Y = 0;
      Width = Dim.Fill(); Height = Dim.Fill();
      ColorScheme = Tema.Standard;

      // --- Meny ---
      var meny = new MenuBar(new MenuBarItem[] {
          new MenuBarItem("Äventyr i skogsbygden", new MenuItem[] {
              new MenuItem("Avsluta", "", () => Application.RequestStop())
              })
          });
      Add(meny);

      // --- Layout ---
      var bildRam = new FrameView("Karaktär") {
        X = 0, Y = 1, Width = Dim.Percent(25), Height = Dim.Percent(50),
        CanFocus = false
      };
      Add(bildRam);
      bildRam.Add(new Label("  O  \n /|\\ \n / \\ ") { X = Pos.Center(), Y = Pos.Center() });

      var statsRam = new FrameView("Stats") {
        X = 0, Y = Pos.Bottom(bildRam), Width = Dim.Percent(25), Height = Dim.Fill(),
        CanFocus = false
      };
      Add(statsRam);

      hälsoMätare = new Label("") { X = 1, Y = 1 };
      statsRam.Add(hälsoMätare);

      var testKnapp = new Button("Ta Skada") { X = 1, Y = 3 };
      testKnapp.Clicked += () => Session.Instans.TaSkada(15);
      statsRam.Add(testKnapp);

      var dialogRam = new FrameView("Dialog") {
        X = Pos.Right(bildRam), Y = 1, Width = Dim.Percent(50), Height = Dim.Fill(),
        CanFocus = false
      };
      Add(dialogRam);

      dialogText = new TextView() {
        X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill(),
        ReadOnly = true, WordWrap = true, CanFocus = false,
        ColorScheme = Tema.Konsol
      };
      dialogRam.Add(dialogText);

      var inventoryRam = new FrameView("Ryggsäck") {
        X = Pos.Right(dialogRam), Y = 1, Width = Dim.Fill(), Height = Dim.Fill(),
        CanFocus = false
      };
      Add(inventoryRam);

      föremålsLista = new ListView(Session.Instans.Ryggsäck) {
        X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Percent(50)
      };
      inventoryRam.Add(föremålsLista);

      föremålsBeskrivning = new TextView {
        X = 0, Y = Pos.Bottom(föremålsLista),
        Width = Dim.Fill(), Height = Dim.Fill(),
        ReadOnly = true, WordWrap = true, CanFocus = false,
        ColorScheme = Tema.Konsol
      };
      inventoryRam.Add(föremålsBeskrivning);

      // --- Logik ---

      föremålsLista.SelectedItemChanged += (ListViewItemEventArgs args) => UppdateraBeskrivning();

      föremålsLista.OpenSelectedItem += (ListViewItemEventArgs args) => {
        var index = föremålsLista.SelectedItem;
        if (index >= 0 && index < Session.Instans.Ryggsäck.Count) {
          string sak = Session.Instans.Ryggsäck[index];
          Session.Instans.AnvändFöremål(sak);

          if (index >= Session.Instans.Ryggsäck.Count) {
            index = Math.Max(0, Session.Instans.Ryggsäck.Count - 1);
            föremålsLista.SelectedItem = index;
                    }
                    
                    UppdateraBeskrivning();
                    föremålsLista.SetNeedsDisplay();
                }
            };

            if (Session.Instans.Ryggsäck.Count > 0) {
                UppdateraBeskrivning();
            }

            Session.Instans.VidFörändring += UppdateraGrafik;
            UppdateraGrafik();
        }

        private void UppdateraBeskrivning() {
            var index = föremålsLista.SelectedItem;
            if (index >= 0 && index < Session.Instans.Ryggsäck.Count) {
                string namn = Session.Instans.Ryggsäck[index];
                föremålsBeskrivning.Text = Session.Instans.HämtaBeskrivningFrånDatabas(namn);
            } else {
                föremålsBeskrivning.Text = "";
            }
        }

        private void UppdateraGrafik() {
            hälsoMätare.Text = $"HP: {Session.Instans.NuvarandeHälsa}/{Session.Instans.MaxHälsa}";
            
            dialogText.Text = string.Join(Environment.NewLine, Session.Instans.SpelLogg);
            if (Session.Instans.SpelLogg.Count > 0) {
                int sistaRaden = Math.Max(0, Session.Instans.SpelLogg.Count - dialogText.Bounds.Height);
                dialogText.ScrollTo(sistaRaden);
            }

            SetNeedsDisplay();

            if (Session.Instans.NuvarandeHälsa <= 0) {
                int val = MessageBox.Query("GAME OVER", "Du har dött.\nVill du spela igen?", "Ja", "Nej");
                if (val == 0)
                    Session.Instans.Återställ();
                else
                    Application.RequestStop();
            }
        }
    }
}
