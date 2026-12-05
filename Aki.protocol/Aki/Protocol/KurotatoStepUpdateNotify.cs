using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoStepUpdateNotify)]
public sealed class KurotatoStepUpdateNotify : IMessage<KurotatoStepUpdateNotify>, IMessage, IEquatable<KurotatoStepUpdateNotify>, IDeepCloneable<KurotatoStepUpdateNotify>, IBufferMessage
{
	public enum StepPbDataOneofCase
	{
		None = 0,
		CombatStepPbData = 15,
		ChestRewardStepPbData = 1,
		ShopStepPbData = 5,
		UpdateWavePbData = 7,
		UpgradeRewardStepPbData = 14,
		PrepareStepPbData = 11,
		EndStepPbData = 9
	}

	private UnknownFieldSet _unknownFields;

	public const int IsStartFieldNumber = 10;

	private bool isStart_;

	public const int CombatStepPbDataFieldNumber = 15;

	public const int ChestRewardStepPbDataFieldNumber = 1;

	public const int ShopStepPbDataFieldNumber = 5;

	public const int UpdateWavePbDataFieldNumber = 7;

	public const int UpgradeRewardStepPbDataFieldNumber = 14;

	public const int PrepareStepPbDataFieldNumber = 11;

	public const int EndStepPbDataFieldNumber = 9;

	private object stepPbData_;

	private StepPbDataOneofCase stepPbDataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsStart
	{
		get
		{
			return isStart_;
		}
		set
		{
			isStart_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoCombatStepPbData CombatStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.CombatStepPbData)
			{
				return null;
			}
			return (KurotatoCombatStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.CombatStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoChestRewardStepPbData ChestRewardStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.ChestRewardStepPbData)
			{
				return null;
			}
			return (KurotatoChestRewardStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.ChestRewardStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopStepPbData ShopStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.ShopStepPbData)
			{
				return null;
			}
			return (KurotatoShopStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.ShopStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoUpdateWavePbData UpdateWavePbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.UpdateWavePbData)
			{
				return null;
			}
			return (KurotatoUpdateWavePbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.UpdateWavePbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoUpgradeRewardStepPbData UpgradeRewardStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.UpgradeRewardStepPbData)
			{
				return null;
			}
			return (KurotatoUpgradeRewardStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.UpgradeRewardStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoPrepareStepPbData PrepareStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.PrepareStepPbData)
			{
				return null;
			}
			return (KurotatoPrepareStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.PrepareStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoEndStepPbData EndStepPbData
	{
		get
		{
			if (stepPbDataCase_ != StepPbDataOneofCase.EndStepPbData)
			{
				return null;
			}
			return (KurotatoEndStepPbData)stepPbData_;
		}
		set
		{
			stepPbData_ = value;
			stepPbDataCase_ = ((value != null) ? StepPbDataOneofCase.EndStepPbData : StepPbDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StepPbDataOneofCase StepPbDataCase => stepPbDataCase_;

	public static KurotatoStepUpdateNotify Create()
	{
		return new KurotatoStepUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoStepUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoStepUpdateNotify(KurotatoStepUpdateNotify other)
		: this()
	{
		isStart_ = other.isStart_;
		switch (other.StepPbDataCase)
		{
		case StepPbDataOneofCase.CombatStepPbData:
			CombatStepPbData = other.CombatStepPbData.Clone();
			break;
		case StepPbDataOneofCase.ChestRewardStepPbData:
			ChestRewardStepPbData = other.ChestRewardStepPbData.Clone();
			break;
		case StepPbDataOneofCase.ShopStepPbData:
			ShopStepPbData = other.ShopStepPbData.Clone();
			break;
		case StepPbDataOneofCase.UpdateWavePbData:
			UpdateWavePbData = other.UpdateWavePbData.Clone();
			break;
		case StepPbDataOneofCase.UpgradeRewardStepPbData:
			UpgradeRewardStepPbData = other.UpgradeRewardStepPbData.Clone();
			break;
		case StepPbDataOneofCase.PrepareStepPbData:
			PrepareStepPbData = other.PrepareStepPbData.Clone();
			break;
		case StepPbDataOneofCase.EndStepPbData:
			EndStepPbData = other.EndStepPbData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoStepUpdateNotify Clone()
	{
		return new KurotatoStepUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStepPbData()
	{
		stepPbDataCase_ = StepPbDataOneofCase.None;
		stepPbData_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoStepUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoStepUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsStart != other.IsStart)
		{
			return false;
		}
		if (!object.Equals(CombatStepPbData, other.CombatStepPbData))
		{
			return false;
		}
		if (!object.Equals(ChestRewardStepPbData, other.ChestRewardStepPbData))
		{
			return false;
		}
		if (!object.Equals(ShopStepPbData, other.ShopStepPbData))
		{
			return false;
		}
		if (!object.Equals(UpdateWavePbData, other.UpdateWavePbData))
		{
			return false;
		}
		if (!object.Equals(UpgradeRewardStepPbData, other.UpgradeRewardStepPbData))
		{
			return false;
		}
		if (!object.Equals(PrepareStepPbData, other.PrepareStepPbData))
		{
			return false;
		}
		if (!object.Equals(EndStepPbData, other.EndStepPbData))
		{
			return false;
		}
		if (StepPbDataCase != other.StepPbDataCase)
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
		if (IsStart)
		{
			num ^= IsStart.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.CombatStepPbData)
		{
			num ^= CombatStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.ChestRewardStepPbData)
		{
			num ^= ChestRewardStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.ShopStepPbData)
		{
			num ^= ShopStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.UpdateWavePbData)
		{
			num ^= UpdateWavePbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.UpgradeRewardStepPbData)
		{
			num ^= UpgradeRewardStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
		{
			num ^= PrepareStepPbData.GetHashCode();
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
		{
			num ^= EndStepPbData.GetHashCode();
		}
		num ^= (int)stepPbDataCase_;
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
		if (stepPbDataCase_ == StepPbDataOneofCase.ChestRewardStepPbData)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ChestRewardStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.ShopStepPbData)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)ShopStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.UpdateWavePbData)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)UpdateWavePbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)EndStepPbData);
		}
		if (IsStart)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsStart);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)PrepareStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.UpgradeRewardStepPbData)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)UpgradeRewardStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.CombatStepPbData)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)CombatStepPbData);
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
		if (IsStart)
		{
			num += 2;
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.CombatStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.ChestRewardStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChestRewardStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.ShopStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShopStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.UpdateWavePbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UpdateWavePbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.UpgradeRewardStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UpgradeRewardStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PrepareStepPbData);
		}
		if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EndStepPbData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoStepUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IsStart)
		{
			IsStart = other.IsStart;
		}
		switch (other.StepPbDataCase)
		{
		case StepPbDataOneofCase.CombatStepPbData:
			if (CombatStepPbData == null)
			{
				CombatStepPbData = new KurotatoCombatStepPbData();
			}
			CombatStepPbData.MergeFrom(other.CombatStepPbData);
			break;
		case StepPbDataOneofCase.ChestRewardStepPbData:
			if (ChestRewardStepPbData == null)
			{
				ChestRewardStepPbData = new KurotatoChestRewardStepPbData();
			}
			ChestRewardStepPbData.MergeFrom(other.ChestRewardStepPbData);
			break;
		case StepPbDataOneofCase.ShopStepPbData:
			if (ShopStepPbData == null)
			{
				ShopStepPbData = new KurotatoShopStepPbData();
			}
			ShopStepPbData.MergeFrom(other.ShopStepPbData);
			break;
		case StepPbDataOneofCase.UpdateWavePbData:
			if (UpdateWavePbData == null)
			{
				UpdateWavePbData = new KurotatoUpdateWavePbData();
			}
			UpdateWavePbData.MergeFrom(other.UpdateWavePbData);
			break;
		case StepPbDataOneofCase.UpgradeRewardStepPbData:
			if (UpgradeRewardStepPbData == null)
			{
				UpgradeRewardStepPbData = new KurotatoUpgradeRewardStepPbData();
			}
			UpgradeRewardStepPbData.MergeFrom(other.UpgradeRewardStepPbData);
			break;
		case StepPbDataOneofCase.PrepareStepPbData:
			if (PrepareStepPbData == null)
			{
				PrepareStepPbData = new KurotatoPrepareStepPbData();
			}
			PrepareStepPbData.MergeFrom(other.PrepareStepPbData);
			break;
		case StepPbDataOneofCase.EndStepPbData:
			if (EndStepPbData == null)
			{
				EndStepPbData = new KurotatoEndStepPbData();
			}
			EndStepPbData.MergeFrom(other.EndStepPbData);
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
			case 10u:
			{
				KurotatoChestRewardStepPbData kurotatoChestRewardStepPbData = new KurotatoChestRewardStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.ChestRewardStepPbData)
				{
					kurotatoChestRewardStepPbData.MergeFrom(ChestRewardStepPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoChestRewardStepPbData);
				ChestRewardStepPbData = kurotatoChestRewardStepPbData;
				break;
			}
			case 42u:
			{
				KurotatoShopStepPbData kurotatoShopStepPbData = new KurotatoShopStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.ShopStepPbData)
				{
					kurotatoShopStepPbData.MergeFrom(ShopStepPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoShopStepPbData);
				ShopStepPbData = kurotatoShopStepPbData;
				break;
			}
			case 58u:
			{
				KurotatoUpdateWavePbData kurotatoUpdateWavePbData = new KurotatoUpdateWavePbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.UpdateWavePbData)
				{
					kurotatoUpdateWavePbData.MergeFrom(UpdateWavePbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoUpdateWavePbData);
				UpdateWavePbData = kurotatoUpdateWavePbData;
				break;
			}
			case 74u:
			{
				KurotatoEndStepPbData kurotatoEndStepPbData = new KurotatoEndStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.EndStepPbData)
				{
					kurotatoEndStepPbData.MergeFrom(EndStepPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoEndStepPbData);
				EndStepPbData = kurotatoEndStepPbData;
				break;
			}
			case 80u:
				IsStart = input.ReadBool();
				break;
			case 90u:
			{
				KurotatoPrepareStepPbData kurotatoPrepareStepPbData = new KurotatoPrepareStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.PrepareStepPbData)
				{
					kurotatoPrepareStepPbData.MergeFrom(PrepareStepPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoPrepareStepPbData);
				PrepareStepPbData = kurotatoPrepareStepPbData;
				break;
			}
			case 114u:
			{
				KurotatoUpgradeRewardStepPbData kurotatoUpgradeRewardStepPbData = new KurotatoUpgradeRewardStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.UpgradeRewardStepPbData)
				{
					kurotatoUpgradeRewardStepPbData.MergeFrom(UpgradeRewardStepPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoUpgradeRewardStepPbData);
				UpgradeRewardStepPbData = kurotatoUpgradeRewardStepPbData;
				break;
			}
			case 122u:
			{
				KurotatoCombatStepPbData kurotatoCombatStepPbData = new KurotatoCombatStepPbData();
				if (stepPbDataCase_ == StepPbDataOneofCase.CombatStepPbData)
				{
					kurotatoCombatStepPbData.MergeFrom(CombatStepPbData);
				}
				input.ReadMessage((IMessage)(object)kurotatoCombatStepPbData);
				CombatStepPbData = kurotatoCombatStepPbData;
				break;
			}
			}
		}
	}
}
