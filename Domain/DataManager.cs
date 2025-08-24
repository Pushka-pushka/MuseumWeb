using MuseumWeb.Domain.Repositories.Abstract;

namespace MuseumWeb.Domain;

public class DataManager
{
    public ITextFieldsRepository TextFields { get; set; }
    public IServiceItemRepository ServiceItems { get; set; }

    public DataManager(ITextFieldsRepository textFieldsRepository, IServiceItemRepository serviceItemRepository)
    {
        TextFields = textFieldsRepository;
        ServiceItems = serviceItemRepository;
    }
}