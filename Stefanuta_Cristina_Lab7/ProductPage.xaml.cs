using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stefanuta_Cristina_Lab7;
using Stefanuta_Cristina_Lab7.Models;

namespace Stefanuta_Cristina_Lab7;

public partial class ProductPage : ContentPage
{
    ShopList sl;
    
    private Product _currentlySelectedItem; 

    public ProductPage(ShopList slist)
    {
        InitializeComponent();
        sl = slist;
        BindingContext = new Product(); 
    }
    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listView.ItemsSource = await App.Database.GetProductsAsync(); 
    }
    

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var product = (Product)BindingContext;
        
        if (product != null && !string.IsNullOrWhiteSpace(product.Description)) 
        {
            await App.Database.SaveProductAsync(product); 
            
            listView.ItemsSource = await App.Database.GetProductsAsync();
            BindingContext = new Product(); 
        }
        else
        {
             await DisplayAlert("Error", "Product description cannot be empty.", "OK");
        }
    }
    
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var productToDelete = _currentlySelectedItem;
        
        if (productToDelete == null)
        {
            await DisplayAlert("Selection Error", "Please select a product from the list to delete.", "OK");
            return;
        }

        await App.Database.DeleteProductAsync(productToDelete);
        
        _currentlySelectedItem = null;
        listView.ItemsSource = await App.Database.GetProductsAsync();
    }
    
    private void OnProductTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is Product tappedProduct)
        {
            if (_currentlySelectedItem != null)
            {
                _currentlySelectedItem.IsSelected = false;
            }

            tappedProduct.IsSelected = true;
            _currentlySelectedItem = tappedProduct;
            
        }
    }
    
    private void OnListViewItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem != null)
        {
            _currentlySelectedItem = e.SelectedItem as Product;
        }
    }
    

    async void OnAddButtonClicked(object sender, EventArgs e)
    {
        Product productToAdd = _currentlySelectedItem;
        
        if (productToAdd == null)
        {
            await DisplayAlert("Selection Error", "Please select a product from the list to add.", "OK");
            return;
        }
        
        if (productToAdd.ID == 0)
        {
            await DisplayAlert("Error", "Selected product must be saved first.", "OK");
            return;
        }

        var lp = new ListProduct()
        {
            ShopListID = sl.ID, 
            ProductID = productToAdd.ID 
        };
        
        await App.Database.SaveListProductAsync(lp);
        
        await Navigation.PopAsync(); 
    }
    
}