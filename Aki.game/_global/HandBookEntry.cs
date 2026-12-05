public class HandBookEntry
{
	public int Id;

	public string CreateTime;

	public uint CreateTimeStampSecond;

	public int Num;

	public bool IsRead;

	public HandBookEntry(int id, string createTime, int num, bool isRead, uint createTimeStampSecond)
	{
		Id = id;
		CreateTime = createTime;
		Num = num;
		IsRead = isRead;
		CreateTimeStampSecond = createTimeStampSecond;
	}
}
