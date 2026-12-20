# B.C. Mechanical contributor guide

Check navigation, image paths and the contact information in all four HTML pages. Keep paths
case-correct for Linux hosting.

## Verification

Serve the repository root locally. Open index.html, projects.html, examples.html and contactus.html.
Verify styles.css and the images directory load. There is no package release.

## Pull requests

Use a branch named `work/<description>` and target `main`. Dependabot may use its own branches. Keep
documentation and tests with the change. Run
`npx --yes markdownlint-cli2@0.25.0 "**/*.md" ".github/**/*.md"` before submitting. Wait for all
required checks and resolve review conversations. Leave merges, tags and production releases to the
maintainer and configured automation.
