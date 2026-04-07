using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassDemoLinq.model
{
    public class Observations:IEnumerable<Bird>
    {
        private List<Bird> _birds;
        public Observations(bool testData = false, int noOfTest = 100)
        {
            _birds = new List<Bird>();

            if (testData)
            {
                PopulateObervations populate = new PopulateObervations();

                populate.Populate(_birds, noOfTest);
            }
        }

        public void Add(Bird bird)
        {
            _birds.Add(bird);
        }
        public void Add(List<Bird> birds)
        {
            _birds.AddRange(birds);
        }

        public List<Bird> Get()
        {
            return new List<Bird>(_birds);
        }

        public void Clear()
        {
            _birds.Clear();
        }

        public override string ToString()
        {
            return "Observationer: [" + string.Join("\n", _birds) + "]";
        }

        public IEnumerator<Bird> GetEnumerator()
        {
            return _birds.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
