import CrudPage from '../../components/CrudPage';
import restaurantService from '../../services/restaurantService';

export default function RestaurantsPage() {
  return (
    <CrudPage
      title="Restaurants"
      description="Create, update, and remove restaurants."
      loadAll={restaurantService.getAll}
      createItem={restaurantService.create}
      updateItem={restaurantService.update}
      deleteItem={restaurantService.remove}
      initialForm={{ name: '', description: '', address: '', phoneNumber: '', email: '' }}
      mapItemToForm={(item) => ({
        name: item.name ?? item.Name ?? '',
        description: item.description ?? item.Description ?? '',
        address: item.address ?? item.Address ?? '',
        phoneNumber: item.phoneNumber ?? item.PhoneNumber ?? '',
        email: item.email ?? item.Email ?? ''
      })}
      createRoles={['Admin']}
      updateRoles={['Admin']}
      deleteRoles={['Admin']}
      formFields={[
        { name: 'name', label: 'Name' },
        { name: 'description', label: 'Description', type: 'textarea' },
        { name: 'address', label: 'Address' },
        { name: 'phoneNumber', label: 'Phone Number' },
        { name: 'email', label: 'Email', type: 'email' }
      ]}
      columns={[
        { key: 'name', label: 'Name' },
        { key: 'address', label: 'Address' },
        { key: 'rating', label: 'Rating' }
      ]}
    />
  );
}

