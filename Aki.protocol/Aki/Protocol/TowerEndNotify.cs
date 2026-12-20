using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TowerEndNotify)]
public sealed class TowerEndNotify : IMessage<TowerEndNotify>, IMessage, IEquatable<TowerEndNotify>, IDeepCloneable<TowerEndNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NeedUpdateSeasonFieldNumber = 15;

	private bool needUpdateSeason_;

	public const int CurrentFloorDataFieldNumber = 11;

	private TowerFloorPb currentFloorData_;

	public const int SuccessFieldNumber = 4;

	private bool success_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedUpdateSeason
	{
		get
		{
			return needUpdateSeason_;
		}
		set
		{
			needUpdateSeason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerFloorPb CurrentFloorData
	{
		get
		{
			return currentFloorData_;
		}
		set
		{
			currentFloorData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Success
	{
		get
		{
			return success_;
		}
		set
		{
			success_ = value;
		}
	}

	public static TowerEndNotify Create()
	{
		return new TowerEndNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerEndNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerEndNotify(TowerEndNotify other)
		: this()
	{
		needUpdateSeason_ = other.needUpdateSeason_;
		currentFloorData_ = ((other.currentFloorData_ != null) ? other.currentFloorData_.Clone() : null);
		success_ = other.success_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerEndNotify Clone()
	{
		return new TowerEndNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerEndNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerEndNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NeedUpdateSeason != other.NeedUpdateSeason)
		{
			return false;
		}
		if (!object.Equals(CurrentFloorData, other.CurrentFloorData))
		{
			return false;
		}
		if (Success != other.Success)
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
		if (NeedUpdateSeason)
		{
			num ^= NeedUpdateSeason.GetHashCode();
		}
		if (currentFloorData_ != null)
		{
			num ^= CurrentFloorData.GetHashCode();
		}
		if (Success)
		{
			num ^= Success.GetHashCode();
		}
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
		if (Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(Success);
		}
		if (currentFloorData_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)CurrentFloorData);
		}
		if (NeedUpdateSeason)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(NeedUpdateSeason);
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
		if (NeedUpdateSeason)
		{
			num += 2;
		}
		if (currentFloorData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurrentFloorData);
		}
		if (Success)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerEndNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.NeedUpdateSeason)
		{
			NeedUpdateSeason = other.NeedUpdateSeason;
		}
		if (other.currentFloorData_ != null)
		{
			if (currentFloorData_ == null)
			{
				CurrentFloorData = new TowerFloorPb();
			}
			CurrentFloorData.MergeFrom(other.CurrentFloorData);
		}
		if (other.Success)
		{
			Success = other.Success;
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
			case 32u:
				Success = input.ReadBool();
				break;
			case 90u:
				if (currentFloorData_ == null)
				{
					CurrentFloorData = new TowerFloorPb();
				}
				input.ReadMessage((IMessage)(object)CurrentFloorData);
				break;
			case 120u:
				NeedUpdateSeason = input.ReadBool();
				break;
			}
		}
	}
}
