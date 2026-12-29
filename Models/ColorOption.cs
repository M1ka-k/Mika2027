using Microsoft.Maui.Graphics;

namespace Mika2027.Models
{
    public class ColorOption
    {
        public string Name { get; set; } = "";
        public Color Swatch { get; set; } = Colors.Transparent;
        public override string ToString() => Name;
    }
}