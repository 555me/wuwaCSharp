using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdateSceneGroupDataRequest)]
public sealed class UpdateSceneGroupDataRequest : IMessage<UpdateSceneGroupDataRequest>, IMessage, IEquatable<UpdateSceneGroupDataRequest>, IDeepCloneable<UpdateSceneGroupDataRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurEntIdFieldNumber = 6;

	private long curEntId_;

	public const int EntityIdsFieldNumber = 13;

	private static readonly FieldCodec<long> _repeated_entityIds_codec = FieldCodec.ForInt64(106u);

	private readonly RepeatedField<long> entityIds_ = new RepeatedField<long>();

	public const int TargetGroupFieldNumber = 3;

	private ESceneRolesGroup targetGroup_;

	public const int IsReplaceFieldNumber = 8;

	private bool isReplace_;

	public const int NeedReserveFieldNumber = 10;

	private bool needReserve_;

	public const int ShowTipsFieldNumber = 15;

	private bool showTips_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurEntId
	{
		get
		{
			return curEntId_;
		}
		set
		{
			curEntId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> EntityIds => entityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ESceneRolesGroup TargetGroup
	{
		get
		{
			return targetGroup_;
		}
		set
		{
			targetGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsReplace
	{
		get
		{
			return isReplace_;
		}
		set
		{
			isReplace_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedReserve
	{
		get
		{
			return needReserve_;
		}
		set
		{
			needReserve_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShowTips
	{
		get
		{
			return showTips_;
		}
		set
		{
			showTips_ = value;
		}
	}

	public static UpdateSceneGroupDataRequest Create()
	{
		return new UpdateSceneGroupDataRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateSceneGroupDataRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateSceneGroupDataRequest(UpdateSceneGroupDataRequest other)
		: this()
	{
		curEntId_ = other.curEntId_;
		entityIds_ = other.entityIds_.Clone();
		targetGroup_ = other.targetGroup_;
		isReplace_ = other.isReplace_;
		needReserve_ = other.needReserve_;
		showTips_ = other.showTips_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdateSceneGroupDataRequest Clone()
	{
		return new UpdateSceneGroupDataRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdateSceneGroupDataRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdateSceneGroupDataRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurEntId != other.CurEntId)
		{
			return false;
		}
		if (!entityIds_.Equals(other.entityIds_))
		{
			return false;
		}
		if (TargetGroup != other.TargetGroup)
		{
			return false;
		}
		if (IsReplace != other.IsReplace)
		{
			return false;
		}
		if (NeedReserve != other.NeedReserve)
		{
			return false;
		}
		if (ShowTips != other.ShowTips)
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
		if (CurEntId != 0L)
		{
			num ^= CurEntId.GetHashCode();
		}
		num ^= ((object)entityIds_).GetHashCode();
		if (TargetGroup != ESceneRolesGroup.GroupNone)
		{
			num ^= TargetGroup.GetHashCode();
		}
		if (IsReplace)
		{
			num ^= IsReplace.GetHashCode();
		}
		if (NeedReserve)
		{
			num ^= NeedReserve.GetHashCode();
		}
		if (ShowTips)
		{
			num ^= ShowTips.GetHashCode();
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
		if (TargetGroup != ESceneRolesGroup.GroupNone)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)TargetGroup);
		}
		if (CurEntId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(CurEntId);
		}
		if (IsReplace)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsReplace);
		}
		if (NeedReserve)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(NeedReserve);
		}
		entityIds_.WriteTo(ref output, _repeated_entityIds_codec);
		if (ShowTips)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(ShowTips);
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
		if (CurEntId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurEntId);
		}
		num += entityIds_.CalculateSize(_repeated_entityIds_codec);
		if (TargetGroup != ESceneRolesGroup.GroupNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TargetGroup);
		}
		if (IsReplace)
		{
			num += 2;
		}
		if (NeedReserve)
		{
			num += 2;
		}
		if (ShowTips)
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
	public void MergeFrom(UpdateSceneGroupDataRequest other)
	{
		if (other != null)
		{
			if (other.CurEntId != 0L)
			{
				CurEntId = other.CurEntId;
			}
			entityIds_.Add((IEnumerable<long>)other.entityIds_);
			if (other.TargetGroup != ESceneRolesGroup.GroupNone)
			{
				TargetGroup = other.TargetGroup;
			}
			if (other.IsReplace)
			{
				IsReplace = other.IsReplace;
			}
			if (other.NeedReserve)
			{
				NeedReserve = other.NeedReserve;
			}
			if (other.ShowTips)
			{
				ShowTips = other.ShowTips;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 24u:
				TargetGroup = (ESceneRolesGroup)input.ReadEnum();
				break;
			case 48u:
				CurEntId = input.ReadInt64();
				break;
			case 64u:
				IsReplace = input.ReadBool();
				break;
			case 80u:
				NeedReserve = input.ReadBool();
				break;
			case 104u:
			case 106u:
				entityIds_.AddEntriesFrom(ref input, _repeated_entityIds_codec);
				break;
			case 120u:
				ShowTips = input.ReadBool();
				break;
			}
		}
	}
}
