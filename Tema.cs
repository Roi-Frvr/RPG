using Terminal.Gui;

namespace RPG {
  public static class Tema {
    public static ColorScheme? Standard { get; private set; }
    public static ColorScheme? Konsol { get; private set; }

    public static void LaddaTema() {
      Standard = new ColorScheme {
        Normal = Application.Driver.MakeAttribute(Color.White, Color.Black),
        Focus = Application.Driver.MakeAttribute(Color.Black, Color.Green),
        HotNormal = Application.Driver.MakeAttribute(Color.Green, Color.Black),
        HotFocus = Application.Driver.MakeAttribute(Color.Black, Color.Green)
      };

      Konsol = new ColorScheme {
        Normal = Application.Driver.MakeAttribute(Color.White, Color.Black),
        Focus = Application.Driver.MakeAttribute(Color.White, Color.Black),
        HotNormal = Application.Driver.MakeAttribute(Color.White, Color.Black),
        HotFocus = Application.Driver.MakeAttribute(Color.White, Color.Black),
        Disabled = Application.Driver.MakeAttribute(Color.Gray, Color.Black)
      };
    }
  }
}
