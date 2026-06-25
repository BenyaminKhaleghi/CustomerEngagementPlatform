using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Domain.Abstractions
{
    public class Result
    {
        protected Result(bool isSuccess, Error error) 
        {
            if (isSuccess && error != Error.None)
                throw new ArgumentException();

            if (!isSuccess && error == Error.None)
                throw new ArgumentException();

            IsSuccess = isSuccess;
            Error = error;

        }
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error Error { get; }
        public static Result Success()
            => new Result(true, Error.None);
        public static Result Failure(Error error)
            => new Result(false, error);
    }
    public class Result<T> : Result
    {
        private readonly T? _value;

        protected Result(
            T value)
            : base(true, Error.None)
        {
            _value = value;
        }

        protected Result(
            Error error)
            : base(false, error)
        {
            _value = default;
        }

        public T Value =>
            IsSuccess
                ? _value!
                : throw new InvalidOperationException(
                    "Cannot access value of failure result.");
        public static Result<T> Create<T>(T? value)
        {
            return value is null
                ? Result<T>.Failure(Error.None)
                : Result<T>.Success(value);
        }
        public static Result<T> Success<T>(T value)
        {
            return Result<T>.Success(value);
        }
        public static implicit operator Result<T>(T value)
        {
            return Success(value);
        }

        public static Result<T> Success(T value)
            => new(value);

        public new static Result<T> Failure(
            Error error)
            => new(error);
    }
}
