using System.ComponentModel.DataAnnotations;

namespace FloraManager.Models
{
    public enum WaterRequirement
    {
        [Display(Name = "Hydrofity (stale w wodzie)")]
        Hydrofity,

        [Display(Name = "Higrofity (duża wilgoć)")]
        Higrofity,

        [Display(Name = "Mezofity (umiarkowane)")]
        Mezofity,

        [Display(Name = "Kserofity (odporne na suszę)")]
        Kserofity
    }

    public enum LightRequirement
    {
        [Display(Name = "Pełne słońce (>6 godzin)")]
        PelneSlonce,

        [Display(Name = "Półcień (3-6 godzin)")]
        Polcien,

        [Display(Name = "Cień (<3 godzin lub rozproszone)")]
        Cien
    }
}