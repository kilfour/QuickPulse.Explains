using QuickPulse.Explains;

namespace QuickPulse.Explains.Tests.BookExamples.Deployment
{
    [DocFile]
    [DocInclude(typeof(DeploymentNotes))]
    public class DeploymentGuide;

    [DocInclude(typeof(RetryNotes), noHeader: true)]
    public class DeploymentNotes;

    [DocHeader("Retry checklist")]
    [DocContent("Review the [retry settings][Retries] or open the [settings page][DeploymentSettings].")]
    [DocLink(typeof(Reference.DeploymentSettings), "Retries", section: "Retry settings")]
    [DocLink(typeof(Reference.DeploymentSettings))]
    public class RetryNotes;
}

namespace QuickPulse.Explains.Tests.BookExamples.Deployment.Operations
{
    [DocFile]
    public class OnCallGuide
    {
        [DocHeader("During an incident")]
        [DocInclude(typeof(DeploymentNotes), noHeader: true)]
        public void DuringAnIncident() { }
    }
}

namespace QuickPulse.Explains.Tests.BookExamples.Deployment.Reference
{
    [DocFile]
    [DocHeader("Retry settings")]
    [DocContent("Set the maximum number of retry attempts.")]
    public class DeploymentSettings;
}
