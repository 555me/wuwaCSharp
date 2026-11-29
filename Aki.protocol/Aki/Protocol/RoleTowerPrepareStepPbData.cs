using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerPrepareStepPbData : IMessage<RoleTowerPrepareStepPbData>, IMessage, IEquatable<RoleTowerPrepareStepPbData>, IDeepCloneable<RoleTowerPrepareStepPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PrepareInfoFieldNumber = 1;

	private RoleTowerPrepareInfo prepareInfo_;

	public const int PrepareSelectionFieldNumber = 2;

	private RoleTowerPrepareSelection prepareSelection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareInfo PrepareInfo
	{
		get
		{
			return prepareInfo_;
		}
		set
		{
			prepareInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareSelection PrepareSelection
	{
		get
		{
			return prepareSelection_;
		}
		set
		{
			prepareSelection_ = value;
		}
	}

	public static RoleTowerPrepareStepPbData Create()
	{
		return new RoleTowerPrepareStepPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareStepPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareStepPbData(RoleTowerPrepareStepPbData other)
		: this()
	{
		prepareInfo_ = ((other.prepareInfo_ != null) ? other.prepareInfo_.Clone() : null);
		prepareSelection_ = ((other.prepareSelection_ != null) ? other.prepareSelection_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareStepPbData Clone()
	{
		return new RoleTowerPrepareStepPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerPrepareStepPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerPrepareStepPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PrepareInfo, other.PrepareInfo))
		{
			return false;
		}
		if (!object.Equals(PrepareSelection, other.PrepareSelection))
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
		if (prepareInfo_ != null)
		{
			num ^= PrepareInfo.GetHashCode();
		}
		if (prepareSelection_ != null)
		{
			num ^= PrepareSelection.GetHashCode();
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
		if (prepareInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)PrepareInfo);
		}
		if (prepareSelection_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)PrepareSelection);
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
		if (prepareInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PrepareInfo);
		}
		if (prepareSelection_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PrepareSelection);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerPrepareStepPbData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.prepareInfo_ != null)
		{
			if (prepareInfo_ == null)
			{
				PrepareInfo = new RoleTowerPrepareInfo();
			}
			PrepareInfo.MergeFrom(other.PrepareInfo);
		}
		if (other.prepareSelection_ != null)
		{
			if (prepareSelection_ == null)
			{
				PrepareSelection = new RoleTowerPrepareSelection();
			}
			PrepareSelection.MergeFrom(other.PrepareSelection);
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
				if (prepareInfo_ == null)
				{
					PrepareInfo = new RoleTowerPrepareInfo();
				}
				input.ReadMessage((IMessage)(object)PrepareInfo);
				break;
			case 18u:
				if (prepareSelection_ == null)
				{
					PrepareSelection = new RoleTowerPrepareSelection();
				}
				input.ReadMessage((IMessage)(object)PrepareSelection);
				break;
			}
		}
	}
}
