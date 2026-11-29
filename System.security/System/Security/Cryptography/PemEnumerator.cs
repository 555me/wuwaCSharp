namespace System.Security.Cryptography;

internal readonly ref struct PemEnumerator(ReadOnlySpan<char> contents)
{
	internal ref struct Enumerator(ReadOnlySpan<char> contents)
	{
		internal readonly ref struct PemFieldItem(ReadOnlySpan<char> contents, PemFields pemFields)
		{
			private readonly ReadOnlySpan<char> _contents = contents;

			private readonly PemFields _pemFields = pemFields;

			public void Deconstruct(out ReadOnlySpan<char> contents, out PemFields pemFields)
			{
				contents = _contents;
				pemFields = _pemFields;
			}
		}

		private ReadOnlySpan<char> _contents = contents;

		private PemFields _pemFields = default;

		public PemFieldItem Current => new PemFieldItem(_contents, _pemFields);

		public bool MoveNext()
		{
			ref ReadOnlySpan<char> contents = ref _contents;
			Index end = _pemFields.Location.End;
			int length = contents.Length;
			int offset = end.GetOffset(length);
			_contents = contents.Slice(offset, length - offset);
			return PemEncoding.TryFind(_contents, out _pemFields);
		}
	}

	private readonly ReadOnlySpan<char> _contents = contents;

	public Enumerator GetEnumerator()
	{
		return new Enumerator(_contents);
	}
}
