// Checks every internal link and #anchor in the built site, and that every imported code sample rendered.
// Usage: node scripts/check-links.mjs [distDir]   (run after `npm run docs:build`)
import { readFileSync, readdirSync, statSync, existsSync } from 'node:fs'
import { join, relative, dirname, posix } from 'node:path'

const dist = process.argv[2] ?? '.vitepress/dist'
const pages = new Map() // "/docs/architecture" -> { ids:Set, html }

function walk(dir) {
  for (const name of readdirSync(dir)) {
    const path = join(dir, name)
    if (statSync(path).isDirectory()) walk(path)
    else if (name.endsWith('.html')) {
      const html = readFileSync(path, 'utf8')
      let route = '/' + relative(dist, path).split('\\').join('/').replace(/\.html$/, '')
      route = route.replace(/\/index$/, '/').replace(/^\/index$/, '/')
      const ids = new Set([...html.matchAll(/\sid="([^"]+)"/g)].map((m) => decodeEntities(m[1])))
      pages.set(route, { ids, html, file: path })
    }
  }
}

function decodeEntities(s) {
  return s.replace(/&amp;/g, '&').replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&quot;/g, '"').replace(/&#39;/g, "'")
}

walk(dist)
const problems = []
const external = new Set()

for (const [route, page] of pages) {
  if (route === '/404') continue
  if (/File not found|ENOENT/.test(page.html)) problems.push(`${route}: an imported code sample was not found`)
  for (const m of page.html.matchAll(/<a\b[^>]*\bhref="([^"]+)"/g)) {
    const href = decodeEntities(m[1])
    if (/^(https?:)?\/\//.test(href)) { external.add(href.split('#')[0]); continue }
    if (/^(mailto:|javascript:)/.test(href)) continue
    const [pathPart, hash] = href.split('#')
    let target = pathPart === '' ? route : pathPart.startsWith('/') ? pathPart : posix.join(route.endsWith('/') ? route : posix.dirname(route) + '/', pathPart)
    target = decodeURIComponent(target).replace(/\.html$/, '')
    if (/\.(svg|png|ico|txt|xml|json|webmanifest)$/.test(target)) {
      if (!existsSync(join(dist, target))) problems.push(`${route}: missing file ${href}`)
      continue
    }
    const linked = pages.get(target) ?? pages.get(target + '/') ?? pages.get(target.replace(/\/$/, ''))
    if (!linked) { problems.push(`${route}: broken link ${href}`); continue }
    if (hash && !linked.ids.has(decodeURIComponent(hash))) problems.push(`${route}: missing anchor ${href}`)
  }
}

if (process.env.LIST_EXTERNAL) for (const url of [...external].sort()) console.log(url)
console.log(`Checked ${pages.size} pages, ${external.size} distinct external URLs (not fetched).`)
if (problems.length) {
  console.error(problems.join('\n'))
  console.error(`${problems.length} problem(s).`)
  process.exit(1)
}
console.log('All internal links, anchors and code imports are valid.')
