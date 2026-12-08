using Project.Customer;
using Project.Owner;

namespace GamingStore.Frontend
{
    // One shared set of services keeps inventory, customer accounts, and sales in sync.
    internal sealed class StoreContext
    {
        public OwnerRepo OwnerRepository { get; private set; }
        public OwnerService OwnerService { get; private set; }
        public CustomerService CustomerService { get; private set; }

        public StoreContext()
        {
            OwnerRepository = new OwnerRepo();
            OwnerRepository.LoadGamesFromFile();
            OwnerRepository.LoadSalesFromFile();
            OwnerService = new OwnerService(OwnerRepository);
            CustomerService = new CustomerService(OwnerRepository);
        }
    }
}
