internal interface IRevocableObject<TK, TV> : IRevocable<TV> where TV : class
{
	TK Key { get; set; }

	TV Value { get; set; }
}
