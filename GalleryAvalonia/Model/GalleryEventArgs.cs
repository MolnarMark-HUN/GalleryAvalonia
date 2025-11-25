using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GalleryAvalonia.Model
{
    public class GalleryEventArgs : EventArgs
    {
        public GalleryPainting Painting { get; }
        public int PaintingNumber { get; }
        public GalleryEventArgs(GalleryPainting painting, int paintingNumber)
        {
            Painting = painting;
            PaintingNumber = paintingNumber;
        }

    }
}
