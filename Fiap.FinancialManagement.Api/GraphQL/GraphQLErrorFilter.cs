using Fiap.FinancialManagement.Application.Exceptions;
using Fiap.FinancialManagement.Application.Validators;
using Fiap.FinancialManagement.Domain.Exceptions;
using FluentValidation;
using HotChocolate.Execution;

namespace Fiap.FinancialManagement.Api.GraphQL;

public class GraphQLErrorFilter : IErrorFilter
{
    private readonly ILogger<GraphQLErrorFilter> _logger;

    public GraphQLErrorFilter(ILogger<GraphQLErrorFilter> logger)
    {
        _logger = logger;
    }

    public IError OnError(IError error)
    {
        if (error.Exception is null)
        {
            return error;
        }

        if (error.Exception is ValidationException validationException)
        {
            return error.WithMessage(validationException.GetSummary()).WithCode("INVALID_REQUEST");
        }

        if (error.Exception is DomainException or NotFoundException)
        {
            return error.WithMessage(error.Exception.Message).WithCode("INVALID_REQUEST");
        }

        _logger.LogError(error.Exception, "Unhandled GraphQL exception");
        return error;
    }
}
