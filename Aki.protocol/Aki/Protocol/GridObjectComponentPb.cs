using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GridObjectComponentPb : IMessage<GridObjectComponentPb>, IMessage, IEquatable<GridObjectComponentPb>, IDeepCloneable<GridObjectComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InitGridPlacementPbInfoFieldNumber = 1;

	private GridPlacementPbInfo initGridPlacementPbInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridPlacementPbInfo InitGridPlacementPbInfo
	{
		get
		{
			return initGridPlacementPbInfo_;
		}
		set
		{
			initGridPlacementPbInfo_ = value;
		}
	}

	public static GridObjectComponentPb Create()
	{
		return new GridObjectComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridObjectComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridObjectComponentPb(GridObjectComponentPb other)
		: this()
	{
		initGridPlacementPbInfo_ = ((other.initGridPlacementPbInfo_ != null) ? other.initGridPlacementPbInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridObjectComponentPb Clone()
	{
		return new GridObjectComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GridObjectComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GridObjectComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(InitGridPlacementPbInfo, other.InitGridPlacementPbInfo))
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
		if (initGridPlacementPbInfo_ != null)
		{
			num ^= InitGridPlacementPbInfo.GetHashCode();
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
		if (initGridPlacementPbInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)InitGridPlacementPbInfo);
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
		if (initGridPlacementPbInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InitGridPlacementPbInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GridObjectComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.initGridPlacementPbInfo_ != null)
		{
			if (initGridPlacementPbInfo_ == null)
			{
				InitGridPlacementPbInfo = new GridPlacementPbInfo();
			}
			InitGridPlacementPbInfo.MergeFrom(other.InitGridPlacementPbInfo);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (initGridPlacementPbInfo_ == null)
			{
				InitGridPlacementPbInfo = new GridPlacementPbInfo();
			}
			input.ReadMessage((IMessage)(object)InitGridPlacementPbInfo);
		}
	}
}
