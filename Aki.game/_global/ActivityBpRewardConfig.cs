using System.Collections.Generic;

public sealed record ActivityBpRewardConfig(int Id, int BpExpItemId, int BpGroup, IReadOnlyList<int> PreviewLimitRewardIds, IReadOnlyList<int> PreviewRewardIds, IReadOnlyList<int> TaskGroupIds, IReadOnlyList<ActivityBpLevelConfig> BpLevels, IReadOnlyList<ActivityBpTaskGroupConfig> TaskGroups, IReadOnlyList<ActivityBpTaskConfig> Tasks);
