using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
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
        try
        {
            var slist = (ShopList)BindingContext;
            slist.Date = DateTime.UtcNow;
    
            Shop selectedShop = (ShopPicker.SelectedItem as Shop);
    
            if (selectedShop == null)
            {
                await DisplayAlert("Eroare Salvare", "Vă rugăm selectați un magazin din listă.", "OK");
                return; 
            }
    
            slist.ShopID = selectedShop.ID; 
    
            await App.Database.SaveShopListAsync(slist);
        
            SelectedShopLabel.Text = $"Magazin salvat: {selectedShop.ShopName}";
        
            await DisplayAlert("Succes", $"Lista a fost asociată cu magazinul {selectedShop.ShopName}", "OK");

        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare neașteptată la salvare", 
                $"A apărut o eroare: {ex.Message}", "OK");
        }
    }
    
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    
    async void OnDeleteShopButtonClicked(object sender, EventArgs e)
    {
        var selectedShop = (ShopPicker.SelectedItem as Shop); 

        if (selectedShop == null)
        {
            await DisplayAlert("Eroare", "Vă rugăm selectați un magazin pentru ștergere.", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Confirmare Ștergere", 
            $"Sunteți sigur că doriți să ștergeți magazinul: {selectedShop.ShopName}?", 
            "Da", "Nu");
    
        if (confirm)
        {
            await App.Database.DeleteShopAsync(selectedShop);
            
            var items = await App.Database.GetShopsAsync();
            ShopPicker.ItemsSource = (System.Collections.IList)items;
            ShopPicker.SelectedItem = null; 
        }
    }
    
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        var shopList = (ShopList)this.BindingContext;

        await Navigation.PushAsync(new ProductPage(shopList));
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
    
        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopName"); 
    
        var shopl = (ShopList)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    
        if (shopl.ShopID != 0)
        {
            var currentShop = items.FirstOrDefault(s => s.ID == shopl.ShopID);
        
            if (currentShop != null)
            {
                ShopPicker.SelectedItem = currentShop;
            
                SelectedShopLabel.Text = $"Magazin salvat: {currentShop.ShopName}";
            }
        }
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