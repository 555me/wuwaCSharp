using System.Collections.Generic;
using CSharpScript.Launcher.Define.SimpleTabel;
using Google.FlatBuffers;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class QuestRefMapBlockTable : TableReader<QuestRefMapBlockRow>
{
	protected override string GetTableName()
	{
		return "QuestRefMapBlockConfig";
	}

	protected override string GetDbFile()
	{
		return "db_questrefmapblock.db";
	}

	protected override string GetIdString()
	{
		return "QuestId";
	}

	public override QuestRefMapBlockRow Parse(ByteBuffer byteBuffer)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		QuestRefMapBlockRow questRefMapBlockRow = new QuestRefMapBlockRow();
		int num = byteBuffer.GetInt(byteBuffer.Position) + byteBuffer.Position;
		int num2 = 0;
		Table val = new Table(num, byteBuffer);
		num2 = val.__offset(4);
		questRefMapBlockRow.QuestId = ((num2 != 0) ? byteBuffer.GetInt(num + num2) : 0);
		questRefMapBlockRow.MapBlockId = new List<int>(TableReaderUtil.ReadArray(6, byteBuffer, num, (ByteBuffer bb, int pos) => bb.GetInt(pos)));
		return questRefMapBlockRow;
	}
}
