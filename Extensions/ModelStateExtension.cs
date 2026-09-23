using Microsoft.AspNetCore.Mvc.ModelBinding;

public static class ModelStateExtension
{
    public static List<string> GetErrorMessages(this ModelStateDictionary dictionary)
    {
        return dictionary.SelectMany( m => m.Value.Errors)
                         .Select(m => m.ErrorMessage)
                         .ToList();
    } 
}