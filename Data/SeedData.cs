using FreeAIHub.Models;

namespace FreeAIHub.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();

        if (!db.BlogPosts.Any())
        {
            db.BlogPosts.AddRange(
                new BlogPostEntity
                {
                    Slug = "how-to-write-high-retention-youtube-scripts-with-ai",
                    Title = "How to Write High-Retention YouTube Scripts with AI",
                    Excerpt = "Learn a practical 5-part structure for hooks, scene pacing, and visual cues so viewers stay past the first 30 seconds.",
                    Category = "AI Script Writing",
                    ReadTime = "5 min read",
                    PublishedAtUtc = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc),
                    RelatedToolRoutesJson = "[\"/ai-script-writer\",\"/ai-youtube-title-generator\",\"/ai-youtube-script-outline\"]",
                    ContentHtml = """
                        <h2>Start with the Promise, Not a Long Intro</h2>
                        <p>Viewers decide within the first 15 to 30 seconds whether a video is worth their time. Instead of opening with channel housekeeping, state the exact outcome or question your video answers.</p>
                        <h2>Break Scripts into Visual Scenes</h2>
                        <p>A strong video script pairs spoken dialogue with what appears on screen. Using scene-by-scene cues—camera direction, B-roll notes, and transitions—keeps editors and solo creators aligned.</p>
                        <h2>Always Edit the AI Draft</h2>
                        <p>Treat generated scripts as a structured first draft. Read the dialogue aloud, trim filler adjectives, and add your own real-world examples before recording.</p>
                    """
                },
                new BlogPostEntity
                {
                    Slug = "writing-better-prompts-for-ai-image-generation",
                    Title = "Writing Better Prompts for AI Image Generation",
                    Excerpt = "Subject, lighting, composition, and style: a repeatable formula to get cleaner results from text-to-image models.",
                    Category = "AI Image Generation",
                    ReadTime = "4 min read",
                    PublishedAtUtc = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc),
                    RelatedToolRoutesJson = "[\"/ai-image-generator\",\"/ai-image-prompt-enhancer\"]",
                    ContentHtml = """
                        <h2>The 4-Part Image Prompt Formula</h2>
                        <p>Vague prompts produce generic images. Combine four concrete elements: <strong>Subject</strong>, <strong>Environment</strong>, <strong>Lighting &amp; Camera</strong>, and <strong>Artistic Style</strong>.</p>
                        <h2>Use Negative Prompts Sparingly</h2>
                        <p>When a model supports negative prompts, specify only clear unwanted artifacts such as blurry text, watermarks, or extra limbs rather than stuffing dozens of unrelated words.</p>
                        <h2>Match Aspect Ratio to Your Platform</h2>
                        <p>Choose 16:9 for YouTube thumbnails and desktop banners, 9:16 for Shorts and Reels, and 1:1 for square social feeds.</p>
                    """
                },
                new BlogPostEntity
                {
                    Slug = "storyboard-video-making-vs-generative-text-to-video",
                    Title = "Storyboard Video Making vs. Generative Text-to-Video",
                    Excerpt = "Understanding how asynchronous AI video models work and when a storyboard slideshow video maker is the smarter choice.",
                    Category = "AI Video Creation",
                    ReadTime = "5 min read",
                    PublishedAtUtc = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
                    RelatedToolRoutesJson = "[\"/ai-video-generator\",\"/ai-script-writer\",\"/ai-video-prompt-enhancer\"]",
                    ContentHtml = """
                        <h2>How Generative Video Models Differ</h2>
                        <p>Generative text-to-video models synthesize motion frames directly from a prompt and typically run asynchronously using job queues. Free-tier availability can change rapidly depending on provider capacity.</p>
                        <h2>Why Storyboard Video Makers Remain Essential</h2>
                        <p>A storyboard video maker pairs a structured script with scene images, captions, and transitions rendered directly in your browser. It is fast, predictable, and ideal for explainers, educational shorts, and narrated slideshows.</p>
                    """
                },
                new BlogPostEntity
                {
                    Slug = "practical-ai-workflows-for-students-and-job-seekers",
                    Title = "Practical AI Workflows for Students and Job Seekers",
                    Excerpt = "Use AI to structure resumes, tailor cover letters, and draft study outlines while keeping your authentic voice.",
                    Category = "Productivity",
                    ReadTime = "4 min read",
                    PublishedAtUtc = new DateTime(2026, 12, 18, 0, 0, 0, DateTimeKind.Utc),
                    RelatedToolRoutesJson = "[\"/ai-resume-generator\",\"/ai-cover-letter-generator\",\"/ai-email-writer\"]",
                    ContentHtml = """
                        <h2>Lead with Measurable Outcomes</h2>
                        <p>When drafting resume bullets or cover letters, provide real metrics—projects shipped, hours saved, or grades achieved—so the generated structure highlights genuine accomplishments.</p>
                        <h2>Verify Every Detail</h2>
                        <p>Never send an unedited AI draft to a recruiter or professor. Review every date, skill, and company name carefully.</p>
                    """
                }
            );
            db.SaveChanges();
        }
    }
}
