using System;
using System.Collections.Generic;

using XPlan;
using XPlan.Activity;

namespace Granden.ElderCareAI
{
    public class TrackerBootstrap : LogicComponent
    {
        public TrackerBootstrap()
        {
            IActivityTracker<List<TrackerInfo>> activityTracker = new ActivityTracker(30);
            activityTracker.OnFeatureTouched += OnFeatureTouched;

            Activity.Init(activityTracker);
        }

        private async void OnFeatureTouched(List<TrackerInfo> trackInfos)
        {
            IAuthRepository repo = GetService<IAuthRepository>();

            if (repo == null || string.IsNullOrEmpty(repo.AccessToken))
                return;

            await new UserTrackerAPI(repo.AccessToken).SendAsync<ActivityTrackRequest, bool>(new ActivityTrackRequest() 
            {
                Items = trackInfos.ConvertAll(t => new ActivityTrackItem() 
                { 
                    Feature   = t.FeatureName, 
                    Timestamp = new DateTimeOffset(t.LateTouched).ToUnixTimeMilliseconds() 
                })
            });
        }
    }
}