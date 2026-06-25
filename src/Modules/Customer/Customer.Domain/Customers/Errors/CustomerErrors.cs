using BuildingBlocks.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Domain.Customers.Errors
{
    public static class CustomerErrors
    {
        public static readonly Error InvalidEmail =
            Error.Failure(
                "Customer.InvalidEmail",
                "Email format is invalid.");

        public static readonly Error EmptyEmail =
            Error.Failure(
                "Customer.EmptyEmail",
                "Email is required.");
        public static readonly Error EmailAlreadyExists =
            Error.Failure(
                "Customer.EmailAlreadyExists",
                "Email already exists.");

        public static readonly Error EmptyFirstName =
            Error.Failure(
                "Customer.EmptyFirstName",
                "First name is required.");

        public static readonly Error EmptyLastName =
            Error.Failure(
                "Customer.EmptyLastName",
                "Last name is required.");
        public static readonly Error InvalidPhoneNumber =
            Error.Failure(
                "Customer.InvalidPhoneNumber",
                "Phone number is invalid");
        public static readonly Error TagAlreadyExists =
            Error.Failure(
                "Customer.TagAlreadyExists",
                "Tag already exists.");
        public static readonly Error CustomerIsBlocked =
            Error.Failure(
                "Customer.CustomerIsBlocked",
                "Customer ss blocked.");

    }
}
