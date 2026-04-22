using MediatR;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Commands.AddCustomer;

public record AddCustomerCommand(string FirstName, string LastName, string Phone, string Email = "") : IRequest<Customer>;
