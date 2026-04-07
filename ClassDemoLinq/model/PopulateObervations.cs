using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassDemoLinq.model
{
    public class PopulateObervations
    {
        private readonly Random rnd = new Random(DateTime.Now.Millisecond);

        // variable til generering af observationer

        private readonly List<string> _birdNames;
        private readonly List<string> _locations;
        private readonly int _minAmount;
        private readonly int _maxAmount;
        private readonly int _namesNo;
        private readonly int _locationNo;


        public PopulateObervations()
        {
            _birdNames = new List<string>()
            {
                "Solsort",
                "Due",
                "BySkade",
                "Nattergal",
                "Bogfinke",
                "Guldspurv",
                "Musvit",
                "Blåmejse",
                "Skovløber",
                "Spætmejse",
                "Stillits",
                "Bramgås",
                "Canadisk Gås",
                "Musvåge",
                "Fiskeørn",
                "Havørn",
                "Hornugle",
                "Stork",
                "Hættemåge"
            };
            _namesNo = _birdNames.Count;

            _locations = new List<string>()
            {
                "Teglstrup Hegn",
                "GribSkov",
                "Esrum Sø",
                "Arresø",
                "Hornbæk Klitplantage",
                "Roskilde Fjord",
                "Boserup SKov",
                "Hven",
                "Mosede Ford",
                "Hvalsø Skov",
                "Orø",
                "Bisserup Skovene",
                "Sorø Sø",
                "Bognæs",
                "Holbæk Fjord",
                "Røsnæs",
                "Asnæs",
                "Sejerø",
                "Hesselø",
                "Sjællands Odde",
                "Møns Klint",
                "Nyord",
                "Fakse bugt",
                "Jonshoved"
            };
            _locationNo = _locations.Count;

            _minAmount = 1;
            _maxAmount = 1000;
        }
        public void Populate(List<Bird> _birds, int numberOfObservations)
        {
            Bird bird = null;
            for (int i = 0; i < numberOfObservations; i++)
            {
                bird = new Bird(_birdNames[rnd.Next(_namesNo)],
                    rnd.Next(_minAmount, _maxAmount + 1),
                    _locations[rnd.Next(_locationNo)]
                    );

                _birds.Add(bird);
            }

        }



    }
}
