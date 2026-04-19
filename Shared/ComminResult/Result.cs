using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ComminResult
{
    public class Result
    {
        private readonly List<Error> errors = [];
        public bool IsSuccess => errors.Count == 0;
        public bool IsFailure => !IsSuccess;
        public IReadOnlyList <Error> Errors => errors;

        protected Result() { }
        protected Result(Error error)
        {
            errors.Add(error);
        }
        protected Result (List<Error> errors)
        {
            this. errors.AddRange(errors);
        } 

        public Result Ok()
        {
            return new Result();
        }

        public static Result Fail(Error error)
        {
            return new Result(error);
        }
        public static Result Fail(List<Error> errors)
        {
            return new Result(errors);
        }
    }

    public class result<T> : Result
    {
        private readonly T value;
        public T _Value=> (IsSuccess)? value: throw new NotImplementedException();
        private result(T value) : base()
        {
            this.value = value;
        }
        private result(Error error) : base(error)
        {
            value=default!;
        }
        private result(List<Error> errors) : base(errors)
        {
            value=default!;
        }
        public static result <T> Ok (T value)
        {
            return new result<T> (value);
        }
        public static new result<T> Fail(Error error)
        {
            return new result<T>(error);
        }
        public static new result<T> Fail(List<Error> errors)
        {
            return new result<T>(errors);
        }
        public static implicit operator result<T>(T value) => Ok (value);
        public static implicit operator result<T>(Error error) => Fail (error);
        public static implicit operator result<T> (List<Error> errors) => Fail (errors);

    }
}
