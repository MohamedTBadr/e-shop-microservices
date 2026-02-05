using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
namespace BuildingBlocks.CQRS
{
    
    public interface ICommand: IRequest<Unit>
    {
    }
    public interface ICommand<out TResponse>:IRequest<TResponse>
    {

    }
}
