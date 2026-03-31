using Microsoft.JSInterop;

namespace YumBlazor.Utility
{
    public static class IJSRuntimeExtension
    {
        public static async Task ToastrSuccess(this IJSRuntime jsRuntime, string message, string title = "Success")
        {
            await jsRuntime.InvokeVoidAsync("showToaster", message, title);
        }
        public static async Task ToastrError(this IJSRuntime jsRuntime, string message, string title = "Error")
        {
            await jsRuntime.InvokeVoidAsync("showToaster", message, title);
        }








        //public static async Task<T> InvokeAsync<T>(IJSRuntime jsRuntime, string identifier, params object[] args)
        //{
        //    try
        //    {
        //        return await jsRuntime.InvokeAsync<T>(identifier, args);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error invoking JavaScript function '{identifier}': {ex.Message}");
        //        throw;
        //    }
        //}
    }
}
