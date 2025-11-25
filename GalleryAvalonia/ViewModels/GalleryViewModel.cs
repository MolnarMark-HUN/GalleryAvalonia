
using GalleryAvalonia.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GalleryAvalonia.ViewModels
{
    public class GalleryViewModel : ViewModelBase
    {
        private GalleryModel _model;
        public ObservableCollection<GalleryPainting> Paintings { get; }
        private int _currentPaintingNumber;

        public ICommand NextCommand { get; }
        public ICommand PrevCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public GalleryViewModel(GalleryModel model)
        {
            _model = new GalleryModel(10);

            Paintings = new ObservableCollection<GalleryPainting>();
            Paintings.Add(_model.GetPainting(0));

            _currentPaintingNumber = 1;

            NextCommand = new RelayCommand(_ => _model.NextPainting());
            PrevCommand = new RelayCommand(_ => _model.PrevPainting());

            _model.PaintingChanged += OnPaintingChanged;
        }
        private void OnPaintingChanged(object? sender, GalleryEventArgs e)
        {
            Paintings.Clear();
            Paintings.Add(e.Painting);

            _currentPaintingNumber = e.PaintingNumber + 1;

            OnPropertyChanged(nameof(NotFirst));
            OnPropertyChanged(nameof(NotLast));
            OnPropertyChanged(nameof(PaintingNumber));
        }
        public bool NotFirst => _currentPaintingNumber != 1;

        public bool NotLast => _currentPaintingNumber != _model.GetNumberOfPaintings();

        public string PaintingNumber =>
            $"{_currentPaintingNumber}/{_model.GetNumberOfPaintings()}";

        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
}
