using OpenTK;
using System;
using System.Drawing;

namespace ConsoleApp3_1
{
    // Clasa utilitara pentru generarea de valori aleatoare
    // Folosita pentru culori, pozitii 3D si numere intregi
    class Randomizer
    {
        private readonly Random random;

        private const int COORDINATE_MIN = -25;
        private const int COORDINATE_MAX = 25;
        private const int COLOR_COMPONENT_MAX = 256;

        // Constructor care initializeaza generatorul de numere aleatoare
        public Randomizer()
        {
            random = new Random();
        }

        // Constructor cu seed pentru predictibilitate in testare
        public Randomizer(int seed)
        {
            random = new Random(seed);
        }

        // Genereaza o culoare RGB aleatoare
        public Color RandomColor()
        {
            return Color.FromArgb(
                random.Next(COLOR_COMPONENT_MAX),
                random.Next(COLOR_COMPONENT_MAX),
                random.Next(COLOR_COMPONENT_MAX));
        }

        // Genereaza un punct 3D cu coordonate aleatoare
        public Vector3 Random3DPoint()
        {
            return new Vector3(
                random.Next(COORDINATE_MIN, COORDINATE_MAX + 1),
                random.Next(COORDINATE_MIN, COORDINATE_MAX + 1),
                random.Next(COORDINATE_MIN, COORDINATE_MAX + 1));
        }

        // Genereaza un intreg aleator in intervalul [-25, 25]
        public int RandomInt() => RandomInt(COORDINATE_MIN, COORDINATE_MAX + 1);

        // Genereaza un intreg aleator in intervalul [minVal, maxVal)
        public int RandomInt(int minVal, int maxVal) => random.Next(minVal, maxVal);

        // Genereaza un intreg aleator in intervalul [0, maxVal)
        public int RandomInt(int maxVal) => random.Next(maxVal);
    }
}
