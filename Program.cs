using Terminal.Gui;

namespace RPG {
  class Program {
    static void Main() {

      Application.Init();
      Tema.LaddaTema();
      Application.Driver.SetCursorVisibility(CursorVisibility.Invisible);
      bool skaStartaSpelet = false;
      
      var menyFönster = new Window("Huvudmeny") {
        X = 0, Y = 0,
        Width = Dim.Fill(), Height = Dim.Fill(),
        ColorScheme = Tema.Standard
      };

      var titel = new Label("Äventyr i skogsbygden") {
        X = Pos.Center(), Y = 5
      };
      menyFönster.Add(titel);
      
      var startKnapp = new Button("Starta äventyr") {
        X = Pos.Center(), Y = Pos.Center() - 1
      };
      startKnapp.Clicked += () => {
        skaStartaSpelet = true;
        Application.RequestStop();
      };
      menyFönster.Add(startKnapp);

      var avslutaKnapp = new Button("Avsluta") {
        X = Pos.Center(), Y = Pos.Center() + 1
      };
      avslutaKnapp.Clicked += () => {
        skaStartaSpelet = false;
        Application.RequestStop();
      };
      menyFönster.Add(avslutaKnapp);

      Application.Run(menyFönster);

      if (skaStartaSpelet) {
        Application.Run(new Fönster());
      }

      Application.Shutdown();
    }
  }
}
