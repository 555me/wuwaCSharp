using System.Reflection;

namespace System.Diagnostics.Tracing;

[DefaultMember("Item")]
internal struct SessionMask(uint mask = 0u)
{
	private uint m_mask = mask & 0xF;

	public static SessionMask All => new SessionMask(15u);

	public ulong ToEventKeywords()
	{
		return (ulong)m_mask << 44;
	}
}
