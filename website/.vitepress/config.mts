import { defineConfig } from 'vitepress'

const repo = 'https://github.com/charliebrock2004/tickwright'

export default defineConfig({
  lang: 'en-GB',
  title: 'Tickwright',
  description: 'An open-source .NET toolkit for server-authoritative multiplayer games and deterministic simulations.',
  cleanUrls: true,
  lastUpdated: false,
  srcExclude: ['README.md'],
  sitemap: { hostname: 'https://tickwright-docs.vercel.app' },
  head: [
    ['link', { rel: 'icon', type: 'image/svg+xml', href: '/logo.svg' }],
    ['meta', { name: 'theme-color', content: '#3f6ad8' }],
    ['meta', { property: 'og:type', content: 'website' }],
    ['meta', { property: 'og:url', content: 'https://tickwright-docs.vercel.app/' }],
    ['meta', { property: 'og:title', content: 'Tickwright' }],
    ['meta', { property: 'og:description', content: 'Fixed-step simulation, server authority, movement validation, networking helpers and replay verification for .NET games.' }],
  ],
  markdown: {
    theme: { light: 'github-light', dark: 'github-dark' },
  },
  themeConfig: {
    logo: { src: '/logo.svg', alt: '' },
    search: { provider: 'local' },
    nav: [
      { text: 'Get started', link: '/guide/getting-started' },
      { text: 'Docs', link: '/docs/architecture', activeMatch: '^/docs/' },
      { text: 'Examples', link: '/examples/', activeMatch: '^/examples/' },
      { text: 'API', link: '/api/', activeMatch: '^/api/' },
      {
        text: 'Project',
        items: [
          { text: 'Features', link: '/features' },
          { text: 'Roadmap', link: '/roadmap' },
          { text: 'Contributing', link: '/contributing' },
          { text: 'Community', link: '/community' },
          { text: 'Changelog', link: `${repo}/blob/main/CHANGELOG.md` },
        ],
      },
    ],
    sidebar: {
      '/guide/': sidebarDocs(),
      '/docs/': sidebarDocs(),
      '/examples/': [
        {
          text: 'Examples',
          items: [
            { text: 'Overview', link: '/examples/' },
            { text: 'Basic simulation', link: '/examples/basic-simulation' },
            { text: 'Multiplayer', link: '/examples/multiplayer' },
            { text: 'Server-authoritative movement', link: '/examples/server-authoritative-movement' },
            { text: 'Replay', link: '/examples/replay' },
          ],
        },
      ],
      '/api/': [
        {
          text: 'API reference',
          items: [
            { text: 'Overview', link: '/api/' },
            { text: 'Tickwright.Core', link: '/api/core' },
            { text: 'Tickwright.Authority', link: '/api/authority' },
            { text: 'Tickwright.Networking', link: '/api/networking' },
            { text: 'Tickwright.Diagnostics', link: '/api/diagnostics' },
          ],
        },
      ],
    },
    socialLinks: [{ icon: 'github', link: repo, ariaLabel: 'Tickwright on GitHub' }],
    editLink: {
      pattern: `${repo}/edit/main/website/:path`,
      text: 'Suggest a change to this page',
    },
    outline: { level: [2, 3] },
    footer: {
      message: 'Released under the <a href="https://github.com/charliebrock2004/tickwright/blob/main/LICENSE">Apache License 2.0</a>.',
      copyright: 'Copyright 2026 The Tickwright Authors',
    },
  },
})

function sidebarDocs() {
  return [
    {
      text: 'Start here',
      items: [
        { text: 'Getting started', link: '/guide/getting-started' },
        { text: 'Installation', link: '/guide/installation' },
      ],
    },
    {
      text: 'Concepts',
      items: [
        { text: 'Architecture', link: '/docs/architecture' },
        { text: 'Simulation core', link: '/docs/simulation-core' },
        { text: 'Authority model', link: '/docs/authority-model' },
        { text: 'Networking', link: '/docs/networking' },
        { text: 'Movement validation', link: '/docs/movement-validation' },
        { text: 'Recording and replay', link: '/docs/recording-and-replay' },
        { text: 'Diagnostics', link: '/docs/diagnostics' },
        { text: 'Testing', link: '/docs/testing' },
        { text: 'Extension points', link: '/docs/extension-points' },
      ],
    },
    {
      text: 'Reference',
      items: [
        { text: 'Unity', link: '/docs/unity' },
        { text: 'Compatibility and versioning', link: '/docs/compatibility' },
        { text: 'Troubleshooting', link: '/docs/troubleshooting' },
      ],
    },
  ]
}
