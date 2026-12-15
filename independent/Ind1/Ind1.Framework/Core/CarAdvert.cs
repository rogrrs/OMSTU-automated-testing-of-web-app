namespace Ind1.Framework.Core
{
    /// <summary>One car advert of the drom.ru catalog.</summary>
    public class CarAdvert
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int? Year { get; set; }

        /// <summary>Engine volume in litres, e.g. 2.5.</summary>
        public double? EngineVolume { get; set; }

        /// <summary>Engine power in horse powers, e.g. 181.</summary>
        public int? Power { get; set; }

        /// <summary>Fuel type as the site shows it, e.g. "бензин".</summary>
        public string Fuel { get; set; }

        /// <summary>Gearbox as the site shows it, e.g. "АКПП".</summary>
        public string Gearbox { get; set; }

        /// <summary>Drive wheels as the site shows it, e.g. "передний".</summary>
        public string Drive { get; set; }

        /// <summary>Mileage in kilometres, e.g. 230000.</summary>
        public int? MileageKm { get; set; }

        /// <summary>Price in roubles, null when the site shows no price.</summary>
        public int? Price { get; set; }
    }
}
