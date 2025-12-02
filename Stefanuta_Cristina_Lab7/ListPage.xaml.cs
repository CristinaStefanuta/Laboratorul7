using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stefanuta_Cristina_Lab7.Models;

namespace Stefanuta_Cristina_Lab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }
    
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        var shopList = (ShopList)this.BindingContext;

        await Navigation.PushAsync(new ProductPage(shopList));
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (ShopList)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
    
    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        if (listView.SelectedItem == null)
        {
            await DisplayAlert("Eroare", "Vă rugăm selectați un produs din listă pentru ștergere.", "OK");
            return;
        }

        var productToDelete = listView.SelectedItem as Product;
    
        if (productToDelete != null)
        {
            var currentShopList = (ShopList)this.BindingContext;

            bool confirm = await DisplayAlert("Confirmare Ștergere", 
                $"Sunteți sigur că doriți să ștergeți produsul: {productToDelete.Description}?", 
                "Da", "Nu");

            if (confirm)
            {
                await App.Database.DeleteProductAsync(productToDelete);

                if (currentShopList != null)
                {
                    listView.ItemsSource = await App.Database.GetProductsAsync(currentShopList.ID);
                }

                listView.SelectedItem = null;
            }
        }
    }
}