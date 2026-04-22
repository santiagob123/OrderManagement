using MediatR;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Application.Queries.GetCustomerByPhone;

public class GetCustomerByPhoneQueryHandler : IRequestHandler<GetCustomerByPhoneQuery, Customer?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCustomerByPhoneQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Customer?> Handle(GetCustomerByPhoneQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Customers.GetByPhoneAsync(request.Phone);
    }
}
