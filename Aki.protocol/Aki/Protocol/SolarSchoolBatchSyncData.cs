using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolBatchSyncData : IMessage<SolarSchoolBatchSyncData>, IMessage, IEquatable<SolarSchoolBatchSyncData>, IDeepCloneable<SolarSchoolBatchSyncData>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		AttrChange = 2,
		UnlockNpc = 4,
		NpcFavorChange = 5,
		JoinInfluence = 6,
		Behave = 8,
		ItemChange = 11,
		ExamFinish = 12,
		ShopBuy = 13,
		CompleteQuest = 14
	}

	private static readonly MessageParser<SolarSchoolBatchSyncData> _parser = new MessageParser<SolarSchoolBatchSyncData>((Func<SolarSchoolBatchSyncData>)(() => new SolarSchoolBatchSyncData()));

	private UnknownFieldSet _unknownFields;

	public const int AttrChangeFieldNumber = 2;

	public const int UnlockNpcFieldNumber = 4;

	public const int NpcFavorChangeFieldNumber = 5;

	public const int JoinInfluenceFieldNumber = 6;

	public const int BehaveFieldNumber = 8;

	public const int ItemChangeFieldNumber = 11;

	public const int ExamFinishFieldNumber = 12;

	public const int ShopBuyFieldNumber = 13;

	public const int CompleteQuestFieldNumber = 14;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolBatchSyncData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttrChangeSyncDataPb AttrChange
	{
		get
		{
			if (dataCase_ != DataOneofCase.AttrChange)
			{
				return null;
			}
			return (AttrChangeSyncDataPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.AttrChange : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockNpcSyncDataPb UnlockNpc
	{
		get
		{
			if (dataCase_ != DataOneofCase.UnlockNpc)
			{
				return null;
			}
			return (UnlockNpcSyncDataPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.UnlockNpc : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcFavorChangeSyncDataPb NpcFavorChange
	{
		get
		{
			if (dataCase_ != DataOneofCase.NpcFavorChange)
			{
				return null;
			}
			return (NpcFavorChangeSyncDataPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.NpcFavorChange : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JoinInfluenceSyncDataPb JoinInfluence
	{
		get
		{
			if (dataCase_ != DataOneofCase.JoinInfluence)
			{
				return null;
			}
			return (JoinInfluenceSyncDataPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.JoinInfluence : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BehaveSyncDataPb Behave
	{
		get
		{
			if (dataCase_ != DataOneofCase.Behave)
			{
				return null;
			}
			return (BehaveSyncDataPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Behave : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemChangeSyncDataPb ItemChange
	{
		get
		{
			if (dataCase_ != DataOneofCase.ItemChange)
			{
				return null;
			}
			return (ItemChangeSyncDataPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ItemChange : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExamFinishSyncDataPb ExamFinish
	{
		get
		{
			if (dataCase_ != DataOneofCase.ExamFinish)
			{
				return null;
			}
			return (ExamFinishSyncDataPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ExamFinish : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopBuySyncDataPb ShopBuy
	{
		get
		{
			if (dataCase_ != DataOneofCase.ShopBuy)
			{
				return null;
			}
			return (ShopBuySyncDataPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ShopBuy : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CompleteQuestSyncDataPb CompleteQuest
	{
		get
		{
			if (dataCase_ != DataOneofCase.CompleteQuest)
			{
				return null;
			}
			return (CompleteQuestSyncDataPb)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.CompleteQuest : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static SolarSchoolBatchSyncData Create()
	{
		return new SolarSchoolBatchSyncData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolBatchSyncData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolBatchSyncData(SolarSchoolBatchSyncData other)
		: this()
	{
		switch (other.DataCase)
		{
		case DataOneofCase.AttrChange:
			AttrChange = other.AttrChange.Clone();
			break;
		case DataOneofCase.UnlockNpc:
			UnlockNpc = other.UnlockNpc.Clone();
			break;
		case DataOneofCase.NpcFavorChange:
			NpcFavorChange = other.NpcFavorChange.Clone();
			break;
		case DataOneofCase.JoinInfluence:
			JoinInfluence = other.JoinInfluence.Clone();
			break;
		case DataOneofCase.Behave:
			Behave = other.Behave.Clone();
			break;
		case DataOneofCase.ItemChange:
			ItemChange = other.ItemChange.Clone();
			break;
		case DataOneofCase.ExamFinish:
			ExamFinish = other.ExamFinish.Clone();
			break;
		case DataOneofCase.ShopBuy:
			ShopBuy = other.ShopBuy.Clone();
			break;
		case DataOneofCase.CompleteQuest:
			CompleteQuest = other.CompleteQuest.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolBatchSyncData Clone()
	{
		return new SolarSchoolBatchSyncData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolBatchSyncData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolBatchSyncData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(AttrChange, other.AttrChange))
		{
			return false;
		}
		if (!object.Equals(UnlockNpc, other.UnlockNpc))
		{
			return false;
		}
		if (!object.Equals(NpcFavorChange, other.NpcFavorChange))
		{
			return false;
		}
		if (!object.Equals(JoinInfluence, other.JoinInfluence))
		{
			return false;
		}
		if (!object.Equals(Behave, other.Behave))
		{
			return false;
		}
		if (!object.Equals(ItemChange, other.ItemChange))
		{
			return false;
		}
		if (!object.Equals(ExamFinish, other.ExamFinish))
		{
			return false;
		}
		if (!object.Equals(ShopBuy, other.ShopBuy))
		{
			return false;
		}
		if (!object.Equals(CompleteQuest, other.CompleteQuest))
		{
			return false;
		}
		if (DataCase != other.DataCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (dataCase_ == DataOneofCase.AttrChange)
		{
			num ^= AttrChange.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.UnlockNpc)
		{
			num ^= UnlockNpc.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.NpcFavorChange)
		{
			num ^= NpcFavorChange.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.JoinInfluence)
		{
			num ^= JoinInfluence.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Behave)
		{
			num ^= Behave.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ItemChange)
		{
			num ^= ItemChange.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ExamFinish)
		{
			num ^= ExamFinish.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ShopBuy)
		{
			num ^= ShopBuy.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.CompleteQuest)
		{
			num ^= CompleteQuest.GetHashCode();
		}
		num ^= (int)dataCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (dataCase_ == DataOneofCase.AttrChange)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)AttrChange);
		}
		if (dataCase_ == DataOneofCase.UnlockNpc)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)UnlockNpc);
		}
		if (dataCase_ == DataOneofCase.NpcFavorChange)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)NpcFavorChange);
		}
		if (dataCase_ == DataOneofCase.JoinInfluence)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)JoinInfluence);
		}
		if (dataCase_ == DataOneofCase.Behave)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Behave);
		}
		if (dataCase_ == DataOneofCase.ItemChange)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)ItemChange);
		}
		if (dataCase_ == DataOneofCase.ExamFinish)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)ExamFinish);
		}
		if (dataCase_ == DataOneofCase.ShopBuy)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)ShopBuy);
		}
		if (dataCase_ == DataOneofCase.CompleteQuest)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)CompleteQuest);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (dataCase_ == DataOneofCase.AttrChange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AttrChange);
		}
		if (dataCase_ == DataOneofCase.UnlockNpc)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UnlockNpc);
		}
		if (dataCase_ == DataOneofCase.NpcFavorChange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcFavorChange);
		}
		if (dataCase_ == DataOneofCase.JoinInfluence)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)JoinInfluence);
		}
		if (dataCase_ == DataOneofCase.Behave)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Behave);
		}
		if (dataCase_ == DataOneofCase.ItemChange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ItemChange);
		}
		if (dataCase_ == DataOneofCase.ExamFinish)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExamFinish);
		}
		if (dataCase_ == DataOneofCase.ShopBuy)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShopBuy);
		}
		if (dataCase_ == DataOneofCase.CompleteQuest)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CompleteQuest);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolBatchSyncData other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.AttrChange:
			if (AttrChange == null)
			{
				AttrChange = new AttrChangeSyncDataPb();
			}
			AttrChange.MergeFrom(other.AttrChange);
			break;
		case DataOneofCase.UnlockNpc:
			if (UnlockNpc == null)
			{
				UnlockNpc = new UnlockNpcSyncDataPb();
			}
			UnlockNpc.MergeFrom(other.UnlockNpc);
			break;
		case DataOneofCase.NpcFavorChange:
			if (NpcFavorChange == null)
			{
				NpcFavorChange = new NpcFavorChangeSyncDataPb();
			}
			NpcFavorChange.MergeFrom(other.NpcFavorChange);
			break;
		case DataOneofCase.JoinInfluence:
			if (JoinInfluence == null)
			{
				JoinInfluence = new JoinInfluenceSyncDataPb();
			}
			JoinInfluence.MergeFrom(other.JoinInfluence);
			break;
		case DataOneofCase.Behave:
			if (Behave == null)
			{
				Behave = new BehaveSyncDataPb();
			}
			Behave.MergeFrom(other.Behave);
			break;
		case DataOneofCase.ItemChange:
			if (ItemChange == null)
			{
				ItemChange = new ItemChangeSyncDataPb();
			}
			ItemChange.MergeFrom(other.ItemChange);
			break;
		case DataOneofCase.ExamFinish:
			if (ExamFinish == null)
			{
				ExamFinish = new ExamFinishSyncDataPb();
			}
			ExamFinish.MergeFrom(other.ExamFinish);
			break;
		case DataOneofCase.ShopBuy:
			if (ShopBuy == null)
			{
				ShopBuy = new ShopBuySyncDataPb();
			}
			ShopBuy.MergeFrom(other.ShopBuy);
			break;
		case DataOneofCase.CompleteQuest:
			if (CompleteQuest == null)
			{
				CompleteQuest = new CompleteQuestSyncDataPb();
			}
			CompleteQuest.MergeFrom(other.CompleteQuest);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 18u:
			{
				AttrChangeSyncDataPb attrChangeSyncDataPb = new AttrChangeSyncDataPb();
				if (dataCase_ == DataOneofCase.AttrChange)
				{
					attrChangeSyncDataPb.MergeFrom(AttrChange);
				}
				input.ReadMessage((IMessage)(object)attrChangeSyncDataPb);
				AttrChange = attrChangeSyncDataPb;
				break;
			}
			case 34u:
			{
				UnlockNpcSyncDataPb unlockNpcSyncDataPb = new UnlockNpcSyncDataPb();
				if (dataCase_ == DataOneofCase.UnlockNpc)
				{
					unlockNpcSyncDataPb.MergeFrom(UnlockNpc);
				}
				input.ReadMessage((IMessage)(object)unlockNpcSyncDataPb);
				UnlockNpc = unlockNpcSyncDataPb;
				break;
			}
			case 42u:
			{
				NpcFavorChangeSyncDataPb npcFavorChangeSyncDataPb = new NpcFavorChangeSyncDataPb();
				if (dataCase_ == DataOneofCase.NpcFavorChange)
				{
					npcFavorChangeSyncDataPb.MergeFrom(NpcFavorChange);
				}
				input.ReadMessage((IMessage)(object)npcFavorChangeSyncDataPb);
				NpcFavorChange = npcFavorChangeSyncDataPb;
				break;
			}
			case 50u:
			{
				JoinInfluenceSyncDataPb joinInfluenceSyncDataPb = new JoinInfluenceSyncDataPb();
				if (dataCase_ == DataOneofCase.JoinInfluence)
				{
					joinInfluenceSyncDataPb.MergeFrom(JoinInfluence);
				}
				input.ReadMessage((IMessage)(object)joinInfluenceSyncDataPb);
				JoinInfluence = joinInfluenceSyncDataPb;
				break;
			}
			case 66u:
			{
				BehaveSyncDataPb behaveSyncDataPb = new BehaveSyncDataPb();
				if (dataCase_ == DataOneofCase.Behave)
				{
					behaveSyncDataPb.MergeFrom(Behave);
				}
				input.ReadMessage((IMessage)(object)behaveSyncDataPb);
				Behave = behaveSyncDataPb;
				break;
			}
			case 90u:
			{
				ItemChangeSyncDataPb itemChangeSyncDataPb = new ItemChangeSyncDataPb();
				if (dataCase_ == DataOneofCase.ItemChange)
				{
					itemChangeSyncDataPb.MergeFrom(ItemChange);
				}
				input.ReadMessage((IMessage)(object)itemChangeSyncDataPb);
				ItemChange = itemChangeSyncDataPb;
				break;
			}
			case 98u:
			{
				ExamFinishSyncDataPb examFinishSyncDataPb = new ExamFinishSyncDataPb();
				if (dataCase_ == DataOneofCase.ExamFinish)
				{
					examFinishSyncDataPb.MergeFrom(ExamFinish);
				}
				input.ReadMessage((IMessage)(object)examFinishSyncDataPb);
				ExamFinish = examFinishSyncDataPb;
				break;
			}
			case 106u:
			{
				ShopBuySyncDataPb shopBuySyncDataPb = new ShopBuySyncDataPb();
				if (dataCase_ == DataOneofCase.ShopBuy)
				{
					shopBuySyncDataPb.MergeFrom(ShopBuy);
				}
				input.ReadMessage((IMessage)(object)shopBuySyncDataPb);
				ShopBuy = shopBuySyncDataPb;
				break;
			}
			case 114u:
			{
				CompleteQuestSyncDataPb completeQuestSyncDataPb = new CompleteQuestSyncDataPb();
				if (dataCase_ == DataOneofCase.CompleteQuest)
				{
					completeQuestSyncDataPb.MergeFrom(CompleteQuest);
				}
				input.ReadMessage((IMessage)(object)completeQuestSyncDataPb);
				CompleteQuest = completeQuestSyncDataPb;
				break;
			}
			}
		}
	}
}
