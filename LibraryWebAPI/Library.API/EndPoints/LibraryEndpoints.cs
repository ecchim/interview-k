using Library.Application.Services;

namespace Library.API.EndPoints
{
    public static class LibraryEndpoints
    {
        public static void MapLibraryEndpoints(this IEndpointRouteBuilder api)
        {
            api.MapGet("/GetOverdueLoans", GetOverdueLoans);
            api.MapGet("/GetTopBooksPerGenre", GetTopBooksPerGenre);
            api.MapGet("/GetAverageLoanDuration", GetAverageLoanDuration);
        }

        private static IResult GetOverdueLoans(LibraryEvaluationService service)
        {
            var result = service.GetOverdueLoans();
            
            return Results.Ok(new
            {
                overdueLoans = result.Data,
                parseErrors = result.ParseErrors,
            });
        }

        private static IResult GetTopBooksPerGenre(LibraryEvaluationService service)
        {
            var result = service.GetTopBooksPerGenre();
            return Results.Ok(new
            {
                topBooksByGenre = result.Data,
                parseErrors = result.ParseErrors,
            });
        }

        private static IResult GetAverageLoanDuration(LibraryEvaluationService service)
        {
            var result = service.GetAverageLoanDuration();
            return Results.Ok(new
            {
                avarageLoanDuration = result.Data,
                parseErrors = result.ParseErrors,
            });
        }
    }
}
