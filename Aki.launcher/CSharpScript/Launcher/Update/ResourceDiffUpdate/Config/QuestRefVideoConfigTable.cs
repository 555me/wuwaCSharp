using CSharpScript.Launcher.Define.SimpleTabel;
using Google.FlatBuffers;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class QuestRefVideoConfigTable : TableReader<QuestRefVideoConfigRow>
{
	protected override string GetTableName()
	{
		return "QuestRefVideoConfig";
	}

	protected override string GetDbFile()
	{
		return "db_questrefvideo.db";
	}

	protected override string GetIdString()
	{
		return "Id";
	}

	public override QuestRefVideoConfigRow Parse(ByteBuffer byteBuffer)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		QuestRefVideoConfigRow questRefVideoConfigRow = new QuestRefVideoConfigRow();
		int num = byteBuffer.GetInt(byteBuffer.Position) + byteBuffer.Position;
		Table val = new Table(num, byteBuffer);
		int num2 = 0;
		num2 = val.__offset(4);
		questRefVideoConfigRow.Id = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(6);
		questRefVideoConfigRow.QuestId = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(8);
		questRefVideoConfigRow.GirlOrBoy = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		num2 = val.__offset(10);
		questRefVideoConfigRow.PakName = ((num2 != 0) ? (val.__string(num + num2) ?? "") : "");
		return questRefVideoConfigRow;
	}
}
