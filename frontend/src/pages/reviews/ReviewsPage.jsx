import { useState } from 'react';
import CrudPage from '../../components/CrudPage';
import reviewService from '../../services/reviewService';

export default function ReviewsPage() {
  const [restaurantId, setRestaurantId] = useState('1');

  return (
    <CrudPage
      title="Reviews"
      description="Read and submit restaurant reviews."
      loadAll={() => reviewService.getAllForRestaurant(restaurantId)}
      createItem={reviewService.create}
      updateItem={reviewService.update}
      deleteItem={reviewService.remove}
      createRoles={[]}
      updateRoles={['Admin','Employee']}
      deleteRoles={['Admin','Employee']}
      initialForm={{ restaurantId: '1', orderId: '', rating: 5, comment: '' }}
      mapItemToForm={(item) => ({
        restaurantId: item.restaurantId ?? item.RestaurantId ?? '1',
        orderId: item.orderId ?? item.OrderId ?? '',
        rating: item.rating ?? item.Rating ?? 5,
        comment: item.comment ?? item.Comment ?? ''
      })}
      formFields={[
        { name: 'restaurantId', label: 'Restaurant ID', type: 'number' },
        { name: 'orderId', label: 'Order ID (optional)', type: 'number' },
        { name: 'rating', label: 'Rating', type: 'number' },
        { name: 'comment', label: 'Comment', type: 'textarea' }
      ]}
      columns={[
        { key: 'userName', label: 'User' },
        { key: 'rating', label: 'Rating' },
        { key: 'comment', label: 'Comment' },
        { key: 'createdAt', label: 'Created', render: (item) => new Date(item.createdAt ?? item.CreatedAt).toLocaleString() }
      ]}
      renderRowActions={() => (
        <button className="button secondary" type="button" onClick={() => setRestaurantId(prompt('Enter restaurant ID to refresh reviews', restaurantId) || restaurantId)}>
          Filter
        </button>
      )}
    />
  );
}
