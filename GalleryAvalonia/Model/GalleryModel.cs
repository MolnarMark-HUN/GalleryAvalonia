using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GalleryAvalonia.Model
{
    public class GalleryModel
    {
        private Random _rnd;
        private List<GalleryPainting> _paintings;
        private int _currentPaintingNumber;

        public event EventHandler<GalleryEventArgs>? PaintingChanged;

        private string[] _adjectives = { "Ethereal", "Fleeting", "Forgotten", "Golden", "Luminous", "Misty", "Nocturnal", "Radiant", "Silent", "Solitary" };

        private string[] _nouns = { "Dream", "Echo", "Garden", "Harbor", "Horizon", "Memory", "Passage", "Reflection", "Twilight", "Whisper" };

        private string[] _painterNames = { "Leonardo da Vinci", "Michelangelo", "Vincent van Gogh", "Claude Monet", "Pablo Picasso" };

        private string[] _artworkConditions = { "Pristine", "Lightly Aged",  "Restored", "Weathered" };


        public GalleryModel(int numOfPaintings) 
        {
            _rnd = new Random();
            _paintings = new List<GalleryPainting>();
            _currentPaintingNumber = 0;

            GenerateGallery(numOfPaintings);
        }
        private void GenerateGallery(int number)
        {
            for (int i = 0; i < number; i++)
            {
                string name = _adjectives[_rnd.Next(_adjectives.Length)] + " " +
                              _nouns[_rnd.Next(_nouns.Length)];

                string creator = _painterNames[_rnd.Next(_painterNames.Length)];
                string condition = _artworkConditions[_rnd.Next(_artworkConditions.Length)];

                int basePrice = _rnd.Next(100, 1001);

                switch (condition)
                {
                    case "Pristine": basePrice *= 10; break;
                    case "Lightly Aged": basePrice *= 7; break;
                    case "Restored": basePrice *= 3; break;
                    case "Weathered": basePrice -= 50; break;
                }

                int imgNum = _rnd.Next(1, 8);
                string imgPath = @$"Assets\{imgNum}.jpg";

                Bitmap img = new Bitmap(imgPath);

                var painting = new GalleryPainting(name, creator, condition, basePrice, img);

                _paintings.Add(painting);
            }
        }

        public GalleryPainting GetPainting(int index)
        {
            if (index < 0 || index >= _paintings.Count)
                return _paintings[0];

            return _paintings[index];
        }

        public int GetNumberOfPaintings() => _paintings.Count;

        public void NextPainting()
        {
            if (_currentPaintingNumber < _paintings.Count - 1)
            {
                _currentPaintingNumber++;
                PaintingChanged?.Invoke(this,
                    new GalleryEventArgs(_paintings[_currentPaintingNumber], _currentPaintingNumber));
            }
        }

        public void PrevPainting()
        {
            if (_currentPaintingNumber > 0)
            {
                _currentPaintingNumber--;
                PaintingChanged?.Invoke(this,
                    new GalleryEventArgs(_paintings[_currentPaintingNumber], _currentPaintingNumber));
            }
        }


    }
}
