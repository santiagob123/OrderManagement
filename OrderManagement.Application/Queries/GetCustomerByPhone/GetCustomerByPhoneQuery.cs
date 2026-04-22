using MediatR;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Queries.GetCustomerByPhone;

public record GetCustomerByPhoneQuery(string Phone) : IRequest<Customer?>;
