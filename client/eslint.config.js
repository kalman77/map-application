// @ts-check
import js from '@eslint/js'
import reactHooks from 'eslint-plugin-react-hooks'
import reactRefresh from 'eslint-plugin-react-refresh'
import { defineConfig, globalIgnores } from 'eslint/config'
import globals from 'globals'
import tseslint from 'typescript-eslint'

/**
 * Layer boundaries (Clean Architecture): each layer lists what it must NOT import.
 * domain ← application ← infrastructure / presentation, wired together in app/.
 */
const outerLayers = (...layers) => layers.map((layer) => `**/${layer}/**`)

const boundaries = [
  {
    files: ['src/domain/**'],
    paths: [
      { name: 'react', message: 'domain/ is plain TypeScript: no React.' },
      { name: 'leaflet', message: 'domain/ is plain TypeScript: no Leaflet.' },
      { name: 'react-leaflet', message: 'domain/ is plain TypeScript: no Leaflet.' },
    ],
    group: outerLayers('application', 'infrastructure', 'presentation', 'app'),
    message: 'domain/ must not depend on outer layers.',
  },
  {
    files: ['src/application/**'],
    paths: [
      { name: 'leaflet', message: 'application/ must not depend on the map library.' },
      { name: 'react-leaflet', message: 'application/ must not depend on the map library.' },
    ],
    group: outerLayers('infrastructure', 'presentation', 'app'),
    message: 'application/ may depend only on domain/.',
  },
  {
    files: ['src/infrastructure/**'],
    paths: [],
    group: outerLayers('presentation', 'app'),
    message: 'infrastructure/ must not depend on the UI.',
  },
  {
    files: ['src/presentation/**'],
    paths: [],
    group: outerLayers('infrastructure', 'app'),
    message: 'presentation/ talks to the server only through application/ hooks.',
  },
].map(({ files, paths, group, message }) => ({
  files,
  rules: {
    'no-restricted-imports': ['error', { paths, patterns: [{ group, message }] }],
  },
}))

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      js.configs.recommended,
      tseslint.configs.recommended,
      reactHooks.configs.flat['recommended-latest'],
      reactRefresh.configs.vite,
    ],
    languageOptions: {
      ecmaVersion: 2023,
      globals: globals.browser,
    },
  },
  ...boundaries,
])
