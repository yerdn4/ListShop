using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;
using ShopList.Maui.Views;
using System.Collections.ObjectModel;

namespace ShopList.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListItem> _items;
        public MainViewModel()
        {
            //Items = new ObservableCollection<ShopListItem>();
            //LoadData();
            LoadItemsAsync();
        }
        //private void LoadData()
        //{
        //    //Items.Add(new ShopListItem
        //    //{
        //    //    Nombre = "leche",
        //    //    Cantidad = 2,
        //    //    Comprado = false
        //    //});
        //    //Items.Add(new ShopListItem
        //    //{
        //    //    Nombre = "pan",
        //    //    Cantidad = 1,
        //    //    Comprado = true
        //    //});
        //    //Items.Add(new ShopListItem
        //    //{
        //    //    Nombre = "Mantequilla",
        //    //    Cantidad = 1,
        //    //    Comprado = false
        //    //});
        //}
        private async Task LoadItemsAsync()
        {
            var allitems = await AppSqliteDatabase.GetAllsync();
            Items = new ObservableCollection<ShopListItem>(allitems);
        }
        [RelayCommand]
        private async Task ShowItemDetailFormAsync(ShopListItem item)
        {
            await Shell.Current.GoToAsync(
                nameof(ItemDetailPage),
                parameters: new Dictionary<string, object>
                {
                    {"Item", item} 
                });
        }

        [RelayCommand]
        private async Task ShowNewFormAsync()
        {
            await Shell.Current.GoToAsync(
                nameof(EditItemPage),
                parameters: new Dictionary<string, object>
                {
                    {"Item", new ShopListItem() },
                   {"RefreshParentAction", RefreshAddedeAction}
                });
        }

        [RelayCommand]
        private async Task DeleteItem(ShopListItem item)
        {
          //Eliminar el articulo de la base de datos
          await AppSqliteDatabase.DeleteAsync(item);
          //Eliminar el articulo del ObservableCollection
          Items.Remove(item);
        }

        protected async Task RefreshAddedeAction(ShopListItem item)
        {
            Items.Add(item);
        }
    }
}


CRUD
